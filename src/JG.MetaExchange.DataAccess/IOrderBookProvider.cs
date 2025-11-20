using JG.MetaExchange.Shared.Entities;

namespace JG.MetaExchange.DataAccess
{
    public interface IOrderBookProvider
    {
        IReadOnlyList<OrderBook> OrderBooks { get; }
        OrderBook OrderBook { get; }
    }
}