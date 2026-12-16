// ============================================================================================
// Vortex Supertrend (10, 3)  -  free NinjaTrader 8 example strategy from Vortex Futures Trade Lab
// https://vortexfuturestradelab.com
//
// FOR EDUCATION ONLY. NOT FINANCIAL ADVICE. USE AT YOUR OWN RISK.
// Trading futures carries a substantial risk of loss. Past or simulated results do not predict future
// results. This strategy is a teaching example of a well-known idea; we do not claim it makes money.
// Test it on a simulated account first. Many prop firms ban automated trading: check your firm's
// rules before running any strategy on an evaluation or funded account.
//
// Times below use your chart's time zone. The defaults assume US Eastern time.
// Rules (same as the simulation on the strategy page): Supertrend with ATR(10) x 3: buy when it flips to up, sell short when it flips to down (reverses). The Supertrend is reset at the start of each trading session. Stop = 2 x ATR(14). Flat by the end time.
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
	public class VortexSupertrend : Strategy
	{
		private ATR atr, atrSt;
		private Series<double> finalUpper, finalLower;
		private Series<int> trendDir;

		protected override void OnStateChange()
		{
			if (State == State.SetDefaults)
			{
				Description = @"Supertrend trend-flip teaching example. ATR(10) x 3, reverses on each flip, ATR stop, flat before the close. Education only. Use the default CME US Index Futures ETH trading hours.";
				Name = "VortexSupertrend";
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
				StPeriod = 10;
				StMultiple = 3.0;
				AtrPeriod = 14;
				AtrStopMultiple = 2.0;
			}
			else if (State == State.DataLoaded)
			{
				atr = ATR(AtrPeriod);
				atrSt = ATR(StPeriod);
				finalUpper = new Series<double>(this);
				finalLower = new Series<double>(this);
				trendDir = new Series<int>(this);
			}
		}

		private bool IsLong { get { return Position.MarketPosition == MarketPosition.Long; } }
		private bool IsShort { get { return Position.MarketPosition == MarketPosition.Short; } }

		protected override void OnBarUpdate()
		{
			if (BarsInProgress != 0) return;
			double hl2 = (High[0] + Low[0]) / 2.0;
			double ub = hl2 + StMultiple * atrSt[0];
			double lb = hl2 - StMultiple * atrSt[0];
			if (CurrentBar == 0 || Bars.IsFirstBarOfSession)
			{
				finalUpper[0] = ub; finalLower[0] = lb; trendDir[0] = 1;
			}
			else
			{
				finalUpper[0] = (ub < finalUpper[1] || Close[1] > finalUpper[1]) ? ub : finalUpper[1];
				finalLower[0] = (lb > finalLower[1] || Close[1] < finalLower[1]) ? lb : finalLower[1];
				if (trendDir[1] == -1 && Close[0] > finalUpper[0]) trendDir[0] = 1;
				else if (trendDir[1] == 1 && Close[0] < finalLower[0]) trendDir[0] = -1;
				else trendDir[0] = trendDir[1];
			}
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
			if (Bars.IsFirstBarOfSession) return;
			bool up = trendDir[0] == 1 && trendDir[1] == -1;
			bool dn = trendDir[0] == -1 && trendDir[1] == 1;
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
		[Range(1, 100)]
		[Display(Name = "Supertrend ATR period", Order = 10, GroupName = "Parameters")]
		public int StPeriod { get; set; }

		[NinjaScriptProperty]
		[Range(0.5, 10)]
		[Display(Name = "Supertrend multiple", Order = 11, GroupName = "Parameters")]
		public double StMultiple { get; set; }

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
