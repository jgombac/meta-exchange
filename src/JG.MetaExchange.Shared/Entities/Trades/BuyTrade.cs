namespace JG.MetaExchange.Shared.Entities.Trades
{
    /// <summary>
    /// Trade initiated by the buyer - results in paying the ask price
    /// </summary>
    public class BuyTrade : Trade
    {
        public override double CalculatePrice()
        {
            return Ask.Price;
        }
    }
}
