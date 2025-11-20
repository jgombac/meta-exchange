using JG.MetaExchange.Shared.Entities.Trades;

namespace JG.MetaExchange.Shared.Entities
{
    public class TradeOrder
    {
        public List<Trade> Trades { get; set; } = [];

        public double TotalAmount => Trades.Sum(t => t.Amount);
        public double TotalPrice => Trades.Sum(t => t.Amount * t.Price);
    }
}
