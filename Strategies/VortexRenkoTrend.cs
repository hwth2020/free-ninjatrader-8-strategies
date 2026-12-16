// ============================================================================================
// Vortex Renko-Style Trend (20-point bricks)  -  free NinjaTrader 8 example strategy from Vortex Futures Trade Lab
// https://vortexfuturestradelab.com
//
// FOR EDUCATION ONLY. NOT FINANCIAL ADVICE. USE AT YOUR OWN RISK.
// Trading futures carries a substantial risk of loss. Past or simulated results do not predict future
// results. This strategy is a teaching example of a well-known idea; we do not claim it makes money.
// Test it on a simulated account first. Many prop firms ban automated trading: check your firm's
// rules before running any strategy on an evaluation or funded account.
//
// Times below use your chart's time zone. The defaults assume US Eastern time.
// Rules (same as the simulation on the strategy page): Renko-style bricks are built from the closes of the 5-minute bars, 20 points per brick, starting fresh each session (a reversal needs a move of two bricks against the last one). Buy when the brick direction turns up, sell short when it turns down (reverses). Stop = 2 x ATR(14). Flat by the end time. This is not a real Renko chart: it applies the brick rules to a time chart.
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
	public class VortexRenkoTrend : Strategy
	{
		private ATR atr;
		private double rkTop, rkBot, rkAnchor;
		private int rkDir, rkPrevDir;
		private bool rkHasAnchor;

		protected override void OnStateChange()
		{
			if (State == State.SetDefaults)
			{
				Description = @"Renko-style brick trend teaching example, built from 5-minute closes so it runs on an ordinary time chart. Reverses when the brick direction flips, ATR stop, flat before the close. Education only. Use the default CME US Index Futures ETH trading hours.";
				Name = "VortexRenkoTrend";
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
				BrickPoints = 20;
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
			if (CurrentBar == 0 || Bars.IsFirstBarOfSession)
			{
				rkDir = 0; rkHasAnchor = false; rkAnchor = 0; rkTop = 0; rkBot = 0;
			}
			rkPrevDir = rkDir;
			double bp = BrickPoints;
			double cl = Close[0];
			if (rkDir == 0)
			{
				if (!rkHasAnchor) { rkAnchor = cl; rkHasAnchor = true; }
				else if (cl >= rkAnchor + bp) { rkDir = 1; rkBot = rkAnchor; rkTop = rkAnchor + bp; }
				else if (cl <= rkAnchor - bp) { rkDir = -1; rkTop = rkAnchor; rkBot = rkAnchor - bp; }
			}
			if (rkDir != 0)
			{
				bool moved = true;
				while (moved)
				{
					moved = false;
					if (rkDir == 1)
					{
						if (cl >= rkTop + bp) { rkBot = rkTop; rkTop += bp; moved = true; }
						else if (cl <= rkBot - bp) { rkDir = -1; rkTop = rkBot; rkBot -= bp; moved = true; }
					}
					else
					{
						if (cl <= rkBot - bp) { rkTop = rkBot; rkBot -= bp; moved = true; }
						else if (cl >= rkTop + bp) { rkDir = 1; rkBot = rkTop; rkTop += bp; moved = true; }
					}
				}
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
			bool up = rkDir == 1 && rkPrevDir != 1;
			bool dn = rkDir == -1 && rkPrevDir != -1;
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
		[Range(1, 200)]
		[Display(Name = "Brick size (points)", Order = 10, GroupName = "Parameters")]
		public double BrickPoints { get; set; }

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
