

namespace MiniTradingStrategySimulator.Config
{
    internal class ConfigManager
    {
        private static readonly ConfigManager _instance = new();
        public static ConfigManager Instance => _instance;

        // TradeSize is a fixed value used only for demonstration purposes.
        // It does NOT represent a real-world trading system, where position sizing is dynamic and risk-based.
        // This keeps the focus on design patterns (Strategy, Factory, Observer) rather than risk modeling.
        public decimal TradeSize { get;  private set; } = 1000m;

        private ConfigManager() { }
    }
}
