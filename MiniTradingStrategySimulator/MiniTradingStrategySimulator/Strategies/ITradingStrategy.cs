using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTradingStrategySimulator.Strategies
{
    internal interface ITradingStrategy
    {
        string Name { get; }
        Signal GenerateSignal(decimal price);
    }
}
