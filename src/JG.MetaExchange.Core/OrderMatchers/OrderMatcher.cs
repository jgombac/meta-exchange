using JG.MetaExchange.Core.Interfaces;
using JG.MetaExchange.DataAccess;
using JG.MetaExchange.Shared.Entities;
using JG.MetaExchange.Shared.Enums;

namespace JG.MetaExchange.Core.OrderMatchers
{
    public class OrderMatcher(IEnumerable<IOrderMatchingStrategy> strategies, IOrderBookProvider bookProvider) : IOrderMatcher
    {
        private readonly Dictionary<OrderTypes, IOrderMatchingStrategy> _strategies = strategies.ToDictionary(x => x.SupportedOrderType);

        public TradeOrder MatchOrder(Order order)
        {
            if (_strategies.TryGetValue(order.Type, out var strategy))
                return strategy.Match(order, bookProvider.OrderBook);

            throw new ArgumentOutOfRangeException(nameof(order), $"Property {nameof(order.Type)} is not set");
        }
    }
}
