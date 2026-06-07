using MiniTradingStrategySimulator.Config;
using MiniTradingStrategySimulator.Market;
using MiniTradingStrategySimulator.Orders;
using MiniTradingStrategySimulator.Strategies;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTradingStrategySimulator.Trader
{
    internal class Trader : IMarketObserver
    {
        private readonly ITradingStrategy _strategy;
        private readonly decimal _tradeSize;

        public Trader(ITradingStrategy strategy)
        {
            _strategy = strategy;
            _tradeSize = ConfigManager.Instance.TradeSize;
        }
        public void UpdatePrice(decimal price)
        {
           Signal signal = _strategy.GenerateSignal(price);
           Order order = CreateOrder(signal, price);
           Execute(order);
        }

        private Order CreateOrder(Signal signal, decimal price)
        {
            return new Order(signal.SignalType, price, _tradeSize);
        }

        private void Execute(Order order)
        {
            Console.WriteLine($"Strategy: {_strategy.Name}");
            if(order.SignalType == SignalType.Hold)
            {
                Console.WriteLine("HOLD - no trade executed");
                return;
            }
            
            Console.WriteLine(
                $"Executing {order.SignalType} | Qty: {Math.Round(order.Quantity)} | Price: {order.Price}"  
            );
        }
    }
}
