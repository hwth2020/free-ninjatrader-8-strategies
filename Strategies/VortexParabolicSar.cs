// ============================================================================================
// Vortex Parabolic SAR (0.02, 0.2)  -  free NinjaTrader 8 example strategy from Vortex Futures Trade Lab
// https://vortexfuturestradelab.com
//
// FOR EDUCATION ONLY. NOT FINANCIAL ADVICE. USE AT YOUR OWN RISK.
// Trading futures carries a substantial risk of loss. Past or simulated results do not predict future
// results. This strategy is a teaching example of a well-known idea; we do not claim it makes money.
// Test it on a simulated account first. Many prop firms ban automated trading: check your firm's
// rules before running any strategy on an evaluation or funded account.
//
// Times below use your chart's time zone. The defaults assume US Eastern time.
// Rules (same as the simulation on the strategy page): buy when the Parabolic SAR flips below price, sell short when it flips above price (reverses). Stop = 2 x ATR(14). Flat by the end time.
// ============================================================================================
#region Using declarations
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using NinjaTrader.Cbi;
using NinjaTrader.Data;
using NinjaTrader.NinjaScript;
using NinjaTrader.NinjaScript.Indicators;
#endregion

namespace NinjaTrader.NinjaScript.Strategies
{
	public class VortexParabolicSar : Strategy
	{
		private ParabolicSAR psar;
		private ATR atr;

		protected override void OnStateChange()
		{
			if (State == State.SetDefaults)
			{
				Description = @"Parabolic SAR flip teaching example. Reverses on each SAR flip, ATR stop, flat before the close. Education only.";
				Name = "VortexParabolicSar";
				Calculate = Calculate.OnBarClose;
				EntriesPerDirection = 1;
				EntryHandling = EntryHandling.AllEntries;
				IsExitOnSessionCloseStrategy = false;
				IsFillLimitOnTouch = false;
				OrderFillResolution = OrderFillResolution.Standard;
				Slippage = 0;
				StartBehavior = StartBehavior.WaitUntilFlat;
				TimeInForce = TimeInForce.Gtc;
				TraceOrders = false;
				RealtimeErrorHandling = RealtimeErrorHandling.StopCancelClose;
				StopTargetHandling = StopTargetHandling.PerEntryExecution;
				BarsRequiredToTrade = 120;
				TradeFromTime = 93500;
				LastEntryTime = 153000;
				FlatByTime = 155500;
				AccelStart = 0.02;
				AccelMax = 0.2;
				AccelStep = 0.02;
				AtrPeriod = 14;
				AtrStopMultiple = 2.0;
			}
			else if (State == State.DataLoaded)
			{
				psar = ParabolicSAR(AccelStart, AccelMax, AccelStep);
				atr = ATR(AtrPeriod);
			}
		}

		private bool IsLong { get { return Position.MarketPosition == MarketPosition.Long; } }
		private bool IsShort { get { return Position.MarketPosition == MarketPosition.Short; } }

		protected override void OnBarUpdate()
		{
			if (BarsInProgress != 0 || CurrentBar < BarsRequiredToTrade) return;
			int t = ToTime(Time[0]);
			if (t >= FlatByTime)
			{
				if (IsLong) ExitLong();
				else if (IsShort) ExitShort();
				return;
			}
			if (t < TradeFromTime) return;
			bool canEnter = t <= LastEntryTime;
			bool nowUp = psar[0] < Close[0];
			bool prevUp = psar[1] < Close[1];
			bool up = nowUp && !prevUp;
			bool dn = !nowUp && prevUp;
			int stopTicks = Math.Max(4, (int)Math.Round(atr[0] * AtrStopMultiple / TickSize));
			if (canEnter && up && !IsLong)
			{
				SetStopLoss(CalculationMode.Ticks, stopTicks);
				EnterLong();
			}
			else if (canEnter && dn && !IsShort)
			{
				SetStopLoss(CalculationMode.Ticks, stopTicks);
				EnterShort();
			}
		}

		#region Properties
		[NinjaScriptProperty]
		[Range(0, 235959)]
		[Display(Name = "Trade from (HHmmss)", Description = "No trades before this bar-close time. Chart time zone.", Order = 1, GroupName = "Hours")]
		public int TradeFromTime { get; set; }

		[NinjaScriptProperty]
		[Range(0, 235959)]
		[Display(Name = "Last entry (HHmmss)", Order = 2, GroupName = "Hours")]
		public int LastEntryTime { get; set; }

		[NinjaScriptProperty]
		[Range(0, 235959)]
		[Display(Name = "Flat by (HHmmss)", Description = "Open positions are closed from this time. No overnight trades.", Order = 3, GroupName = "Hours")]
		public int FlatByTime { get; set; }

		[NinjaScriptProperty]
		[Range(0.001, 0.5)]
		[Display(Name = "SAR acceleration", Order = 10, GroupName = "Parameters")]
		public double AccelStart { get; set; }

		[NinjaScriptProperty]
		[Range(0.01, 1)]
		[Display(Name = "SAR maximum", Order = 11, GroupName = "Parameters")]
		public double AccelMax { get; set; }

		[NinjaScriptProperty]
		[Range(0.001, 0.5)]
		[Display(Name = "SAR step", Order = 12, GroupName = "Parameters")]
		public double AccelStep { get; set; }

		[NinjaScriptProperty]
		[Range(1, 100)]
		[Display(Name = "ATR period", Order = 20, GroupName = "Parameters")]
		public int AtrPeriod { get; set; }

		[NinjaScriptProperty]
		[Range(0.5, 10)]
		[Display(Name = "ATR stop multiple", Order = 21, GroupName = "Parameters")]
		public double AtrStopMultiple { get; set; }

		#endregion
	}
}
