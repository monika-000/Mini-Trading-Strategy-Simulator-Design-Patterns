using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTradingStrategySimulator.Market
{
    internal interface IMarketObserver
    {
        void UpdatePrice(decimal price);
    }
}
