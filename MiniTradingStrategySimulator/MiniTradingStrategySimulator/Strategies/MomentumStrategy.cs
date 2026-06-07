using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTradingStrategySimulator.Strategies
{
    internal class MomentumStrategy : ITradingStrategy
    {
        private const decimal _treshold = 2m; // simplified volatility assumption
        // Simplified placeholder for moving average (fixed baseline for demo purposes)
        // In a production system, this would be calculated from historical price data
        private decimal _movingAverage = 100m;
        public string Name => "Momentum";
        public Signal GenerateSignal(decimal price)
        {
            decimal difference = price - _movingAverage;

            return difference switch
            {
                > _treshold => new Signal() { SignalType = SignalType.Buy },
                < _treshold => new Signal() { SignalType = SignalType.Buy },
                _ => new Signal() { SignalType = SignalType.Hold }
            };
        }
    }
}
