using JG.MetaExchange.Shared.Entities;

namespace JG.MetaExchange.Core.Interfaces
{
    public interface IOrderMatcher
    {
        TradeOrder MatchOrder(Order order);
    }
}
