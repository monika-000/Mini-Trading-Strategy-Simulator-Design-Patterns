using MiniTradingStrategySimulator.Config;
using MiniTradingStrategySimulator.Factory;
using MiniTradingStrategySimulator.Market;
using MiniTradingStrategySimulator.Strategies;
using MiniTradingStrategySimulator.Trader;
using System.Diagnostics;


Console.WriteLine("=== Trading Simulator Starting ===");

//1. Create config
ConfigManager configManager = ConfigManager.Instance;

//2. Create market
Market market = new Market();

//3. Create startegies
StrategyFactory factory = new StrategyFactory();
ITradingStrategy momentum = factory.CreateStrategy(StrategyType.Momentum);
ITradingStrategy meanReversion = factory.CreateStrategy(StrategyType.MeanReversion);

//4. Create tradrs (each traders uses strategy)
Trader traderMomentum = new Trader(momentum);
Trader traderMeanReversion = new Trader(meanReversion);

//5. Subscribe traders to market
market.Subscribe(traderMomentum);
market.Subscribe(traderMeanReversion);

Console.WriteLine("Traders subscribed to market.\n");

//6.Simulate price change
decimal[] prices = { 100m, 102m, 101m, 105m, 210m, 212m, 95m, 103m };
foreach (var price in prices)
{
    Console.WriteLine($"Market Price Update: {price}");
    market.SetPrice(price);
}

Console.WriteLine("\n=== Simulation Finished ===");



