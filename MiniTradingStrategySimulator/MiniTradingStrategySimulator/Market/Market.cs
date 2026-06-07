using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTradingStrategySimulator.Market
{
    internal class Market
    {
        private List<IMarketObserver> _observers = new();
        
        public void Subscribe(IMarketObserver observer)
        {
            _observers.Add(observer);
        }

        public void SetPrice(decimal price)
        {
            foreach(var observer in _observers)
            {
                observer.UpdatePrice(price);
            }
        }
    }
}
