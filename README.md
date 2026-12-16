# Free NinjaTrader 8 strategies, with honest test results

25 well-known strategy ideas written in NinjaScript for NinjaTrader 8. Each one has a five-year test on Micro Nasdaq (MNQ),
shown as it came out: **9 ended ahead after costs and 16 lost money.**

> **Education only. Not financial advice. Use at your own risk.** Trading futures carries a substantial risk of loss.
> We do not claim any of these strategies is profitable. Many prop firms ban automated trading: check your firm's rules first.

**Website: [vortexfuturestradelab.com](https://vortexfuturestradelab.com/)**

Free tools and guides on the site:

- [Prop firm Monte Carlo calculator](https://vortexfuturestradelab.com/prop-firm-monte-carlo.html): estimate your chance of passing an evaluation
- [Consistency rule, drawdown and position size calculator](https://vortexfuturestradelab.com/prop-firm-consistency-calculator.html)
- [Trailing drawdown panel for NinjaTrader 8](https://vortexfuturestradelab.com/drawdown-panel.html)
- [Prop firm list](https://vortexfuturestradelab.com/prop-firm-list.html)
- [Free footprint chart for NinjaTrader 8](https://vortexfuturestradelab.com/ninjatrader-8-footprint-chart-free.html)
- [How to copy trades between NinjaTrader accounts](https://vortexfuturestradelab.com/copy-trades-between-ninjatrader-accounts.html)

## Mirror Deck: NinjaTrader 8 trade copier (paid, 7-day trial)

Copy trades from one account to several, with an account dashboard. [Mirror Deck page](https://vortexfuturestradelab.com/mirrordeck.html)

- [Video: demo on simulated accounts](https://youtu.be/Q8i_Rq_nm3E)
- [Video: live trade copy on simulated accounts](https://youtu.be/n_xZtS6J2Do)

## Mirror Deck Rotator: rotate trades across accounts (paid, 7-day trial)

Sends each new trade to the next account in turn. **Some prop firms may not allow this: check your firm's rules first.**
[Mirror Deck Rotator page](https://vortexfuturestradelab.com/mirror-deck-rotator.html)

- [Account rotation explained, with firm rules](https://vortexfuturestradelab.com/prop-firm-account-rotation-strategy.html)
- [Video: rotate trades across accounts](https://youtu.be/BKA8_QnDaQM)

## TapePrint: footprint chart for NinjaTrader 8

TapePrint Lite is free; TapePrint Pro is paid. [TapePrint page](https://vortexfuturestradelab.com/tapeprint.html)

- [Footprint without Order Flow+: setup guide](https://vortexfuturestradelab.com/ninjatrader-8-footprint-without-order-flow-plus.html)
- [Footprint cumulative delta explained](https://vortexfuturestradelab.com/footprint-cumulative-delta-ninjatrader-8.html)
- [Video: TapePrint demo](https://youtu.be/LHbg15OPivM)
- [Video: free footprint chart setup](https://youtu.be/k1yhUZJuGCs)

## Videos

YouTube channel: [@VortexFuturesTradeLab](https://www.youtube.com/@VortexFuturesTradeLab)

- [I tested 25 famous NinjaTrader strategies: 16 lost money](https://youtu.be/HzhFDaXSAOo)
- [Opening range breakout on MNQ: 5-year backtest](https://youtu.be/lJCMfm1dD50)
- [Keltner channel strategy: 5-year test](https://youtu.be/8zs9uYpc-9c)
- [Prior-day high/low breakout: 5-year test](https://youtu.be/24DuAmkOe4s)
- [Can you backtest in NinjaTrader 8 for free?](https://youtu.be/zYTYf2nEtTM)
- [Would a free strategy pass an Apex 50K evaluation?](https://youtu.be/mVH4XW6g-v8)
- [Free drawdown panel for NinjaTrader 8](https://youtu.be/sUtJJ2uNArw)

## Results

| Strategy (source code) | Net after costs | Profit factor | Trades | Details |
|---|---|---|---|---|
| [Keltner Channel Breakout (20, 2 x ATR)](Strategies/VortexKeltnerBreakout.cs) | +$16,477 | 1.13 | 2,309 | [test](https://vortexfuturestradelab.com/ninjatrader-8-keltner-channel-strategy.html) |
| [Prior-Day High/Low Breakout](Strategies/VortexPriorDayBreakout.cs) | +$11,863 | 1.17 | 1,028 | [test](https://vortexfuturestradelab.com/ninjatrader-8-prior-day-high-low-breakout-strategy.html) |
| [Donchian Channel Breakout (20/10)](Strategies/VortexDonchianBreakout.cs) | +$9,921 | 1.05 | 3,327 | [test](https://vortexfuturestradelab.com/ninjatrader-8-donchian-channel-breakout-strategy.html) |
| [Opening Range Breakout (30 min)](Strategies/VortexOpeningRangeBreakout.cs) | +$7,086 | 1.07 | 1,180 | [test](https://vortexfuturestradelab.com/ninjatrader-8-opening-range-breakout-strategy.html) |
| [SMA Crossover (20/50)](Strategies/VortexSmaCross.cs) | +$5,639 | 1.05 | 1,850 | [test](https://vortexfuturestradelab.com/ninjatrader-8-sma-crossover-strategy.html) |
| [EMA Ribbon (8/13/21/34/55)](Strategies/VortexEmaRibbon.cs) | +$3,889 | 1.03 | 2,681 | [test](https://vortexfuturestradelab.com/ninjatrader-8-trend-following-strategies.html#ribbon) |
| [Floor Pivot Reversal (S1/R1)](Strategies/VortexPivotReversal.cs) | +$2,351 | 1.05 | 688 | [test](https://vortexfuturestradelab.com/ninjatrader-8-pivot-points-strategy.html) |
| [Gap Fade (gap fill)](Strategies/VortexGapFade.cs) | +$1,150 | 1.06 | 387 | [test](https://vortexfuturestradelab.com/ninjatrader-8-gap-fill-strategy.html) |
| [EMA Crossover (9/21)](Strategies/VortexEmaCross.cs) | +$400 | 1.00 | 3,800 | [test](https://vortexfuturestradelab.com/ninjatrader-8-trend-following-strategies.html#ema) |
| [Bollinger Squeeze Breakout (20, 2)](Strategies/VortexBollingerSqueeze.cs) | -$475 | 0.98 | 695 | [test](https://vortexfuturestradelab.com/ninjatrader-8-bollinger-squeeze-strategy.html) |
| [Supertrend (10, 3)](Strategies/VortexSupertrend.cs) | -$2,745 | 0.98 | 2,310 | [test](https://vortexfuturestradelab.com/ninjatrader-8-trend-following-strategies.html#st) |
| [Ichimoku Cloud Breakout (9/26/52)](Strategies/VortexIchimokuCloud.cs) | -$2,975 | 0.97 | 1,855 | [test](https://vortexfuturestradelab.com/ninjatrader-8-ichimoku-cloud-strategy.html) |
| [Fibonacci Retracement (61.8%)](Strategies/VortexFibRetracement.cs) | -$5,501 | 0.90 | 1,106 | [test](https://vortexfuturestradelab.com/ninjatrader-8-fibonacci-retracement-strategy.html) |
| [Engulfing Candle (pullback)](Strategies/VortexEngulfingCandle.cs) | -$6,420 | 0.93 | 2,464 | [test](https://vortexfuturestradelab.com/ninjatrader-8-engulfing-candle-strategy.html) |
| [ADX + DI Cross (14, 20)](Strategies/VortexAdxDiCross.cs) | -$7,364 | 0.94 | 3,254 | [test](https://vortexfuturestradelab.com/ninjatrader-8-trend-following-strategies.html#adx) |
| [RSI(2) Pullback](Strategies/VortexRsi2Pullback.cs) | -$8,583 | 0.91 | 3,318 | [test](https://vortexfuturestradelab.com/ninjatrader-8-mean-reversion-strategies.html#rsi2) |
| [VWAP Reversion (2 sigma)](Strategies/VortexVwapReversion.cs) | -$9,264 | 0.95 | 2,832 | [test](https://vortexfuturestradelab.com/ninjatrader-8-mean-reversion-strategies.html#vwap) |
| [Renko-Style Trend (20-point bricks)](Strategies/VortexRenkoTrend.cs) | -$11,890 | 0.96 | 5,696 | [test](https://vortexfuturestradelab.com/ninjatrader-8-renko-strategy.html) |
| [Stochastic Reversal (14, 3, 3)](Strategies/VortexStochasticReversal.cs) | -$12,245 | 0.95 | 4,364 | [test](https://vortexfuturestradelab.com/ninjatrader-8-mean-reversion-strategies.html#stoch) |
| [CCI Reversal (20, 100)](Strategies/VortexCciReversal.cs) | -$12,849 | 0.94 | 6,456 | [test](https://vortexfuturestradelab.com/ninjatrader-8-mean-reversion-strategies.html#cci) |
| [Inside Bar Breakout](Strategies/VortexInsideBarBreakout.cs) | -$18,526 | 0.91 | 4,523 | [test](https://vortexfuturestradelab.com/ninjatrader-8-inside-bar-strategy.html) |
| [MACD Signal Cross (12/26/9)](Strategies/VortexMacdCross.cs) | -$18,909 | 0.94 | 6,828 | [test](https://vortexfuturestradelab.com/ninjatrader-8-trend-following-strategies.html#macd) |
| [Bollinger Bands Reversion (20, 2)](Strategies/VortexBollingerReversion.cs) | -$19,304 | 0.93 | 5,147 | [test](https://vortexfuturestradelab.com/ninjatrader-8-mean-reversion-strategies.html#bb) |
| [Parabolic SAR (0.02, 0.2)](Strategies/VortexParabolicSar.cs) | -$22,503 | 0.94 | 7,989 | [test](https://vortexfuturestradelab.com/ninjatrader-8-trend-following-strategies.html#psar) |
| [Heikin-Ashi Trend Flip](Strategies/VortexHeikinAshiTrend.cs) | -$47,164 | 0.92 | 20,614 | [test](https://vortexfuturestradelab.com/ninjatrader-8-heikin-ashi-strategy.html) |

One MNQ contract, 5-minute bars, October 2021 to October 2026, $0.50 commission per side and one tick of slippage.
This is our own simulation in Python, **not** a NinjaTrader Strategy Analyzer run, so your results will differ.
Hypothetical or simulated performance results have inherent limitations. Unlike an actual performance record, simulated results do not represent actual trading, and no simulation can fully account for slippage, liquidity, latency, order-queue position or your own behaviour. Simulated results are not a prediction of future results.

## Install

1. Download a `.cs` file from the `Strategies` folder.
2. Save it in `Documents\NinjaTrader 8\bin\Custom\Strategies`.
3. In NinjaTrader open **New > NinjaScript Editor** and press **F5**. Do this only when you have no open position and nothing running live.
4. Test it in Strategy Analyzer, or on a simulated account.

More: [all strategy pages](https://vortexfuturestradelab.com/free-ninjatrader-8-strategies.html) - [can you backtest in NinjaTrader 8 for free?](https://vortexfuturestradelab.com/backtest-in-ninjatrader-8-for-free.html)

## Licence

The code and this README are released under the [MIT licence](LICENSE).

Vortex Futures Trade Lab is not a prop firm and is not affiliated with NinjaTrader or any firm. NinjaTrader is a trademark of its owner.
