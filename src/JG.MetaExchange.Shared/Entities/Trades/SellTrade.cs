namespace JG.MetaExchange.Shared.Entities.Trades
{
    /// <summary>
    /// Trade initiated by the seller - results in receiving the bid price
    /// </summary>
    public class SellTrade : Trade
    {
        public override double CalculatePrice()
        {
            return Bid.Price;
        }
    }
}
