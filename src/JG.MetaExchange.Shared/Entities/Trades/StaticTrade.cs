namespace JG.MetaExchange.Shared.Entities.Trades
{
    /// <summary>
    /// Trade initiated by the exchange at midpoint price
    /// </summary>
    public class StaticTrade : Trade
    {
        public override double CalculatePrice()
        {
            return (Ask.Price + Bid.Price) / 2d;
        }
    }
}
