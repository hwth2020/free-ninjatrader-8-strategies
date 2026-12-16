// ============================================================================================
// Vortex VWAP Reversion (+/- 2 sigma)  -  free NinjaTrader 8 example strategy from Vortex Futures Trade Lab
// https://vortexfuturestradelab.com
//
// FOR EDUCATION ONLY. NOT FINANCIAL ADVICE. USE AT YOUR OWN RISK.
// Trading futures carries a substantial risk of loss. Past or simulated results do not predict future
// results. This strategy is a teaching example of a well-known idea; we do not claim it makes money.
// Test it on a simulated account first. Many prop firms ban automated trading: check your firm's
// rules before running any strategy on an evaluation or funded account.
//
// Times below use your chart's time zone. The defaults assume US Eastern time.
// Rules (same as the simulation on the strategy page): session VWAP anchored at the 09:30 open with volume-weighted standard-deviation bands. From 10:00, buy when the close is below VWAP - 2 sigma, sell short above VWAP + 2 sigma; exit when the close returns to VWAP. Stop = 2 x ATR(14). Flat by the end time.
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
	public class VortexVwapReversion : Strategy
	{
		private ATR atr;
		private double cumV, cumPV, cumPV2;

		protected override void OnStateChange()
		{
			if (State == State.SetDefaults)
			{
				Description = @"VWAP mean-reversion teaching example. Session VWAP with 2 sigma bands, exit at VWAP, ATR stop, flat before the close. Education only. Use the default CME US Index Futures ETH trading hours.";
				Name = "VortexVwapReversion";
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
				AnchorTime = 93500;
				EarliestEntry = 100000;
				BandSigmas = 2.0;
				AtrPeriod = 14;
				AtrStopMultiple = 2.0;
			}
			else if (State == State.DataLoaded)
			{
				atr = ATR(AtrPeriod);
			}
		}

		private bool IsLong { get { return Position.MarketPosition == MarketPosition.Long; } }
		private bool IsShort { get { return Position.MarketPosition == MarketPosition.Short; } }

		protected override void OnBarUpdate()
		{
			if (BarsInProgress != 0) return;
			if (CurrentBar == 0 || Bars.IsFirstBarOfSession) { cumV = 0; cumPV = 0; cumPV2 = 0; }
			int tt = ToTime(Time[0]);
			if (tt >= AnchorTime && tt <= 160000)
			{
				double tp = (High[0] + Low[0] + Close[0]) / 3.0;
				cumV += Volume[0]; cumPV += tp * Volume[0]; cumPV2 += tp * tp * Volume[0];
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
			if (t < EarliestEntry || cumV <= 0) return;
			double vwap = cumPV / cumV;
			double sigma = Math.Sqrt(Math.Max(0, cumPV2 / cumV - vwap * vwap));
			if (IsLong && Close[0] >= vwap) ExitLong();
			if (IsShort && Close[0] <= vwap) ExitShort();
			if (!canEnter || Position.MarketPosition != MarketPosition.Flat || sigma <= 0) return;
			int stopTicks = Math.Max(4, (int)Math.Round(atr[0] * AtrStopMultiple / TickSize));
			if (Close[0] < vwap - BandSigmas * sigma)
			{
				SetStopLoss(CalculationMode.Ticks, stopTicks);
				EnterLong();
			}
			else if (Close[0] > vwap + BandSigmas * sigma)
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
		[Range(0, 235959)]
		[Display(Name = "VWAP anchor (HHmmss)", Description = "VWAP starts from the bar closing at this time. Default 093500 = the 09:30 open.", Order = 10, GroupName = "Parameters")]
		public int AnchorTime { get; set; }

		[NinjaScriptProperty]
		[Range(0, 235959)]
		[Display(Name = "Earliest entry (HHmmss)", Order = 11, GroupName = "Parameters")]
		public int EarliestEntry { get; set; }

		[NinjaScriptProperty]
		[Range(0.5, 5)]
		[Display(Name = "Band width (sigmas)", Order = 12, GroupName = "Parameters")]
		public double BandSigmas { get; set; }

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
