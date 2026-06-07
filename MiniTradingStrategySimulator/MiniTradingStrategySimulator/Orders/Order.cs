using MiniTradingStrategySimulator.Config;
using MiniTradingStrategySimulator.Strategies;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTradingStrategySimulator.Orders
{
    internal class Order
    {
        public SignalType SignalType { get; }
        public decimal Quantity { get; }
        public decimal Price { get; }
        public decimal TradeSize { get; }

        
        public Order(SignalType signalType, decimal price, decimal tradeSize)
        {
            SignalType = signalType;
            Quantity = tradeSize / price;
            Price = price;
            TradeSize = tradeSize;
        }
    }
}
