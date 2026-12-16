// ============================================================================================
// Vortex Stochastic Reversal (14, 3, 3)  -  free NinjaTrader 8 example strategy from Vortex Futures Trade Lab
// https://vortexfuturestradelab.com
//
// FOR EDUCATION ONLY. NOT FINANCIAL ADVICE. USE AT YOUR OWN RISK.
// Trading futures carries a substantial risk of loss. Past or simulated results do not predict future
// results. This strategy is a teaching example of a well-known idea; we do not claim it makes money.
// Test it on a simulated account first. Many prop firms ban automated trading: check your firm's
// rules before running any strategy on an evaluation or funded account.
//
// Times below use your chart's time zone. The defaults assume US Eastern time.
// Rules (same as the simulation on the strategy page): buy when %K crosses above %D while both are below 20; sell short when %K crosses below %D while both are above 80. Exit a long when %K goes above 80, a short when it goes below 20. Stop = 2 x ATR(14). Flat by the end time.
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
	public class VortexStochasticReversal : Strategy
	{
		private Stochastics st;
		private ATR atr;

		protected override void OnStateChange()
		{
			if (State == State.SetDefaults)
			{
				Description = @"Slow stochastic overbought/oversold teaching example. Trades %K/%D crosses in the extremes, ATR stop, flat before the close. Education only.";
				Name = "VortexStochasticReversal";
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
				StochK = 14;
				StochD = 3;
				StochSmooth = 3;
				Oversold = 20;
				Overbought = 80;
				AtrPeriod = 14;
				AtrStopMultiple = 2.0;
			}
			else if (State == State.DataLoaded)
			{
				st = Stochastics(StochD, StochK, StochSmooth);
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
			if (IsLong && st.K[0] > Overbought) ExitLong();
			if (IsShort && st.K[0] < Oversold) ExitShort();
			if (!canEnter || Position.MarketPosition != MarketPosition.Flat) return;
			bool upx = CrossAbove(st.K, st.D, 1);
			bool dnx = CrossBelow(st.K, st.D, 1);
			int stopTicks = Math.Max(4, (int)Math.Round(atr[0] * AtrStopMultiple / TickSize));
			if (upx && st.K[0] < Oversold && st.D[0] < Oversold)
			{
				SetStopLoss(CalculationMode.Ticks, stopTicks);
				EnterLong();
			}
			else if (dnx && st.K[0] > Overbought && st.D[0] > Overbought)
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
		[Range(2, 100)]
		[Display(Name = "%K period", Order = 10, GroupName = "Parameters")]
		public int StochK { get; set; }

		[NinjaScriptProperty]
		[Range(1, 50)]
		[Display(Name = "%D period", Order = 11, GroupName = "Parameters")]
		public int StochD { get; set; }

		[NinjaScriptProperty]
		[Range(1, 50)]
		[Display(Name = "%K smoothing", Order = 12, GroupName = "Parameters")]
		public int StochSmooth { get; set; }

		[NinjaScriptProperty]
		[Range(1, 49)]
		[Display(Name = "Oversold level", Order = 13, GroupName = "Parameters")]
		public double Oversold { get; set; }

		[NinjaScriptProperty]
		[Range(51, 99)]
		[Display(Name = "Overbought level", Order = 14, GroupName = "Parameters")]
		public double Overbought { get; set; }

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
