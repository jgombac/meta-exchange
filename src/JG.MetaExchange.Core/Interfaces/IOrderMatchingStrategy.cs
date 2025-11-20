using JG.MetaExchange.Shared.Entities;
using JG.MetaExchange.Shared.Enums;

namespace JG.MetaExchange.Core.Interfaces
{
    public interface IOrderMatchingStrategy
    {
        OrderTypes SupportedOrderType { get; }
        TradeOrder Match(Order order, OrderBook orderBook);
    }
}
