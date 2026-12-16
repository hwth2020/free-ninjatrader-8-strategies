// ============================================================================================
// Vortex RSI(2) Pullback  -  free NinjaTrader 8 example strategy from Vortex Futures Trade Lab
// https://vortexfuturestradelab.com
//
// FOR EDUCATION ONLY. NOT FINANCIAL ADVICE. USE AT YOUR OWN RISK.
// Trading futures carries a substantial risk of loss. Past or simulated results do not predict future
// results. This strategy is a teaching example of a well-known idea; we do not claim it makes money.
// Test it on a simulated account first. Many prop firms ban automated trading: check your firm's
// rules before running any strategy on an evaluation or funded account.
//
// Times below use your chart's time zone. The defaults assume US Eastern time.
// Rules (same as the simulation on the strategy page): buy when RSI(2) is below 10 and the close is above the 100-bar SMA; sell short when RSI(2) is above 90 and the close is below the 100-bar SMA. Exit longs when RSI(2) > 60, shorts when RSI(2) < 40. Stop = 2 x ATR(14). Flat by the end time.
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
	public class VortexRsi2Pullback : Strategy
	{
		private RSI rsi;
		private SMA trend;
		private ATR atr;

		protected override void OnStateChange()
		{
			if (State == State.SetDefaults)
			{
				Description = @"Short-term RSI(2) pullback teaching example, traded with a 100-bar trend filter. ATR stop, flat before the close. Education only.";
				Name = "VortexRsi2Pullback";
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
				TrendPeriod = 100;
				EntryLevel = 10;
				ExitLevel = 60;
				AtrPeriod = 14;
				AtrStopMultiple = 2.0;
			}
			else if (State == State.DataLoaded)
			{
				rsi = RSI(2, 1);
				trend = SMA(TrendPeriod);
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
			if (IsLong && rsi[0] > ExitLevel) ExitLong();
			if (IsShort && rsi[0] < 100 - ExitLevel) ExitShort();
			if (!canEnter || Position.MarketPosition != MarketPosition.Flat) return;
			int stopTicks = Math.Max(4, (int)Math.Round(atr[0] * AtrStopMultiple / TickSize));
			if (rsi[0] < EntryLevel && Close[0] > trend[0])
			{
				SetStopLoss(CalculationMode.Ticks, stopTicks);
				EnterLong();
			}
			else if (rsi[0] > 100 - EntryLevel && Close[0] < trend[0])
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
		[Range(10, 400)]
		[Display(Name = "Trend filter SMA (bars)", Order = 10, GroupName = "Parameters")]
		public int TrendPeriod { get; set; }

		[NinjaScriptProperty]
		[Range(1, 30)]
		[Display(Name = "RSI entry level", Description = "Long below this, short above 100 minus this.", Order = 11, GroupName = "Parameters")]
		public double EntryLevel { get; set; }

		[NinjaScriptProperty]
		[Range(40, 90)]
		[Display(Name = "RSI exit level", Description = "Longs exit above this, shorts below 100 minus this.", Order = 12, GroupName = "Parameters")]
		public double ExitLevel { get; set; }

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
