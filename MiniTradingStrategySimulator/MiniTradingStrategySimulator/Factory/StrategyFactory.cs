using MiniTradingStrategySimulator.Strategies;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTradingStrategySimulator.Factory
{
    internal class StrategyFactory
    {
        public ITradingStrategy CreateStrategy(StrategyType strategy)
        {
            return strategy switch
            {
                StrategyType.Momentum => new MomentumStrategy(),
                StrategyType.MeanReversion => new MeanReversionStrategy(),
                _ => throw new ArgumentOutOfRangeException(nameof(strategy), "Invalid strategy type")
            };
        }
    }
}
