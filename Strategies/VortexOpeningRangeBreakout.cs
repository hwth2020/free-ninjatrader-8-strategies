// ============================================================================================
// Vortex Opening Range Breakout (30 min)  -  free NinjaTrader 8 example strategy from Vortex Futures Trade Lab
// https://vortexfuturestradelab.com
//
// FOR EDUCATION ONLY. NOT FINANCIAL ADVICE. USE AT YOUR OWN RISK.
// Trading futures carries a substantial risk of loss. Past or simulated results do not predict future
// results. This strategy is a teaching example of a well-known idea; we do not claim it makes money.
// Test it on a simulated account first. Many prop firms ban automated trading: check your firm's
// rules before running any strategy on an evaluation or funded account.
//
// Times below use your chart's time zone. The defaults assume US Eastern time.
// Rules (same as the simulation on the strategy page): range = high/low of the first 30 minutes (09:30-10:00). After 10:00, the first bar that closes outside the range triggers one trade per day. Stop = other side of the range, target = 1 x range size. Flat by the end time.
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
	public class VortexOpeningRangeBreakout : Strategy
	{
		private double orHigh, orLow;
		private bool orReady, tradedToday;
		private DateTime lastDate = DateTime.MinValue;

		protected override void OnStateChange()
		{
			if (State == State.SetDefaults)
			{
				Description = @"Opening range breakout teaching example. One trade per day after the first 30-minute range, stop at the other side of the range, target one range away. Education only.";
				Name = "VortexOpeningRangeBreakout";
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
				RangeEndTime = 100000;
				TargetRangeMultiple = 1.0;
			}
			else if (State == State.DataLoaded)
			{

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
			if (Time[0].Date != lastDate)
			{
				lastDate = Time[0].Date;
				orHigh = double.MinValue; orLow = double.MaxValue; orReady = false; tradedToday = false;
			}
			if (t <= RangeEndTime)
			{
				orHigh = Math.Max(orHigh, High[0]);
				orLow = Math.Min(orLow, Low[0]);
				if (t == RangeEndTime) orReady = true;
				return;
			}
			if (!orReady || tradedToday || !canEnter || Position.MarketPosition != MarketPosition.Flat) return;
			double range = orHigh - orLow;
			if (range <= 0) return;
			int targetTicks = Math.Max(4, (int)Math.Round(range * TargetRangeMultiple / TickSize));
			if (Close[0] > orHigh)
			{
				SetStopLoss(CalculationMode.Ticks, Math.Max(4, (int)Math.Round((Close[0] - orLow) / TickSize)));
				SetProfitTarget(CalculationMode.Ticks, targetTicks);
				EnterLong();
				tradedToday = true;
			}
			else if (Close[0] < orLow)
			{
				SetStopLoss(CalculationMode.Ticks, Math.Max(4, (int)Math.Round((orHigh - Close[0]) / TickSize)));
				SetProfitTarget(CalculationMode.Ticks, targetTicks);
				EnterShort();
				tradedToday = true;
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
		[Display(Name = "Opening range ends (HHmmss)", Description = "The range covers the bars from the 09:30 open to this time. Default 100000 = first 30 minutes.", Order = 10, GroupName = "Parameters")]
		public int RangeEndTime { get; set; }

		[NinjaScriptProperty]
		[Range(0.25, 5)]
		[Display(Name = "Target (x range size)", Order = 11, GroupName = "Parameters")]
		public double TargetRangeMultiple { get; set; }

		#endregion
	}
}
