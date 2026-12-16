// ============================================================================================
// Vortex Fibonacci Retracement (36-bar swing, 61.8%)  -  free NinjaTrader 8 example strategy from Vortex Futures Trade Lab
// https://vortexfuturestradelab.com
//
// FOR EDUCATION ONLY. NOT FINANCIAL ADVICE. USE AT YOUR OWN RISK.
// Trading futures carries a substantial risk of loss. Past or simulated results do not predict future
// results. This strategy is a teaching example of a well-known idea; we do not claim it makes money.
// Test it on a simulated account first. Many prop firms ban automated trading: check your firm's
// rules before running any strategy on an evaluation or funded account.
//
// Times below use your chart's time zone. The defaults assume US Eastern time.
// Rules (same as the simulation on the strategy page): the swing is the highest high and lowest low of the last 36 bars (current bar included), and it must be at least 3 x ATR(14) tall. If the low came before the high (up swing), buy when a bar trades down to the 61.8% retracement level or below but closes back above it; if the high came first (down swing), sell short on the mirror image. Target = the swing extreme (at least 4 ticks away), stop = 2 x ATR(14). One trade a day, flat by the end time.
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
	public class VortexFibRetracement : Strategy
	{
		private MAX hh;
		private MIN ll;
		private ATR atr;
		private bool tradedToday;

		protected override void OnStateChange()
		{
			if (State == State.SetDefaults)
			{
				Description = @"Fibonacci retracement teaching example. Buys the 61.8% pullback of a 36-bar swing and aims for the swing extreme, ATR stop, one trade a day, flat before the close. Education only. Use the default CME US Index Futures ETH trading hours.";
				Name = "VortexFibRetracement";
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
				SwingBars = 36;
				MinSwingAtr = 3.0;
				FibLevel = 0.618;
				AtrPeriod = 14;
				AtrStopMultiple = 2.0;
			}
			else if (State == State.DataLoaded)
			{
				hh = MAX(High, SwingBars);
				ll = MIN(Low, SwingBars);
				atr = ATR(AtrPeriod);
			}
		}

		private bool IsLong { get { return Position.MarketPosition == MarketPosition.Long; } }
		private bool IsShort { get { return Position.MarketPosition == MarketPosition.Short; } }

		protected override void OnBarUpdate()
		{
			if (BarsInProgress != 0) return;
			if (CurrentBar == 0 || Bars.IsFirstBarOfSession) tradedToday = false;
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
			if (tradedToday || !canEnter || Position.MarketPosition != MarketPosition.Flat) return;
			double top = hh[0];
			double bot = ll[0];
			double rng = top - bot;
			if (rng < MinSwingAtr * atr[0]) return;
			int hiAgo = HighestBar(High, SwingBars);
			int loAgo = LowestBar(Low, SwingBars);
			int stopTicks = Math.Max(4, (int)Math.Round(atr[0] * AtrStopMultiple / TickSize));
			if (loAgo > hiAgo)
			{
				double level = top - FibLevel * rng;
				if (Low[0] <= level && Close[0] > level && Low[0] > bot && top - Close[0] >= 4 * TickSize)
				{
					SetStopLoss(CalculationMode.Ticks, stopTicks);
					SetProfitTarget(CalculationMode.Ticks, (int)Math.Round((top - Close[0]) / TickSize));
					EnterLong();
					tradedToday = true;
				}
			}
			else if (hiAgo > loAgo)
			{
				double level = bot + FibLevel * rng;
				if (High[0] >= level && Close[0] < level && High[0] < top && Close[0] - bot >= 4 * TickSize)
				{
					SetStopLoss(CalculationMode.Ticks, stopTicks);
					SetProfitTarget(CalculationMode.Ticks, (int)Math.Round((Close[0] - bot) / TickSize));
					EnterShort();
					tradedToday = true;
				}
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
		[Range(10, 200)]
		[Display(Name = "Swing lookback (bars)", Order = 10, GroupName = "Parameters")]
		public int SwingBars { get; set; }

		[NinjaScriptProperty]
		[Range(0.5, 10)]
		[Display(Name = "Smallest swing (x ATR)", Order = 11, GroupName = "Parameters")]
		public double MinSwingAtr { get; set; }

		[NinjaScriptProperty]
		[Range(0.2, 0.9)]
		[Display(Name = "Retracement level", Order = 12, GroupName = "Parameters")]
		public double FibLevel { get; set; }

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
