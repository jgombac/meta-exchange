namespace JG.MetaExchange.Shared.Entities.Trades
{
    /// <summary>
    /// Represents a trade between a bid and an ask order
    /// Note: Price calculation is deferred to derived classes (Different policies for buy/sell orders)
    /// </summary>
    public abstract class Trade
    {
        public Order Bid { get; set; } = new();
        public Order Ask { get; set; } = new();

        public double Amount { get; set; }

        public double Price => CalculatePrice();
        public abstract double CalculatePrice();

        public override string ToString()
        {
            return $"Trade(Price: {Price}, Amount: {Amount}, Bid: {Bid}, Ask: {Ask})";
        }
    }
}
