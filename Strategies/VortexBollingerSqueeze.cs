// ============================================================================================
// Vortex Bollinger Squeeze Breakout (20, 2)  -  free NinjaTrader 8 example strategy from Vortex Futures Trade Lab
// https://vortexfuturestradelab.com
//
// FOR EDUCATION ONLY. NOT FINANCIAL ADVICE. USE AT YOUR OWN RISK.
// Trading futures carries a substantial risk of loss. Past or simulated results do not predict future
// results. This strategy is a teaching example of a well-known idea; we do not claim it makes money.
// Test it on a simulated account first. Many prop firms ban automated trading: check your firm's
// rules before running any strategy on an evaluation or funded account.
//
// Times below use your chart's time zone. The defaults assume US Eastern time.
// Rules (same as the simulation on the strategy page): a squeeze is a bar where the Bollinger bandwidth is the lowest of the last 50 bars. If a squeeze was seen in the previous 3 bars, a close above the upper band buys and a close below the lower band sells short. Exit when the close crosses the middle band the other way. Stop = 2 x ATR(14). Flat by the end time.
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
	public class VortexBollingerSqueeze : Strategy
	{
		private Bollinger bb;
		private ATR atr;
		private MIN minBw;
		private Series<double> bw;
		private Series<bool> sq;

		protected override void OnStateChange()
		{
			if (State == State.SetDefaults)
			{
				Description = @"Bollinger squeeze breakout teaching example. Waits for low volatility, trades the break of the bands, exits at the middle band, ATR stop, flat before the close. Education only.";
				Name = "VortexBollingerSqueeze";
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
				BandPeriod = 20;
				BandDeviations = 2.0;
				SqueezeLookback = 50;
				AtrPeriod = 14;
				AtrStopMultiple = 2.0;
			}
			else if (State == State.DataLoaded)
			{
				bb = Bollinger(BandDeviations, BandPeriod);
				atr = ATR(AtrPeriod);
				bw = new Series<double>(this);
				sq = new Series<bool>(this);
				minBw = MIN(bw, SqueezeLookback);
			}
		}

		private bool IsLong { get { return Position.MarketPosition == MarketPosition.Long; } }
		private bool IsShort { get { return Position.MarketPosition == MarketPosition.Short; } }

		protected override void OnBarUpdate()
		{
			if (BarsInProgress != 0) return;
			bw[0] = (bb.Upper[0] - bb.Lower[0]) / bb.Middle[0];
			sq[0] = CurrentBar >= 80 && bw[0] <= minBw[0] + 1E-12;
			if (CurrentBar < BarsRequiredToTrade) return;
			int t = ToTime(Time[0]);
			if (t >= FlatByTime)
			{
				if (IsLong) ExitLong();
				else if (IsShort) ExitShort();
				return;
			}
			if (t < TradeFromTime) return;
			bool canEnter = t <= LastEntryTime;
			if (IsLong && Close[0] < bb.Middle[0]) ExitLong();
			if (IsShort && Close[0] > bb.Middle[0]) ExitShort();
			bool recent = sq[1] || sq[2] || sq[3];
			if (!canEnter || Position.MarketPosition != MarketPosition.Flat || !recent) return;
			int stopTicks = Math.Max(4, (int)Math.Round(atr[0] * AtrStopMultiple / TickSize));
			if (Close[0] > bb.Upper[0])
			{
				SetStopLoss(CalculationMode.Ticks, stopTicks);
				EnterLong();
			}
			else if (Close[0] < bb.Lower[0])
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
		[Range(2, 200)]
		[Display(Name = "Band period", Order = 10, GroupName = "Parameters")]
		public int BandPeriod { get; set; }

		[NinjaScriptProperty]
		[Range(0.5, 5)]
		[Display(Name = "Band deviations", Order = 11, GroupName = "Parameters")]
		public double BandDeviations { get; set; }

		[NinjaScriptProperty]
		[Range(10, 200)]
		[Display(Name = "Squeeze lookback (bars)", Order = 12, GroupName = "Parameters")]
		public int SqueezeLookback { get; set; }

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
