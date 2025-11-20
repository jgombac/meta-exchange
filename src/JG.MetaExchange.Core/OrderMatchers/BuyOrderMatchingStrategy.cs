using JG.MetaExchange.Shared.Entities;
using JG.MetaExchange.Shared.Entities.Trades;
using JG.MetaExchange.Shared.Enums;

namespace JG.MetaExchange.Core.OrderMatchers
{
    public class BuyOrderMatchingStrategy : BaseOrderMatchingStrategy
    {
        public override OrderTypes SupportedOrderType => OrderTypes.Buy;

        protected override List<Order> GetCandidateOrders(OrderBook orderBook) => orderBook.Asks;

        protected override bool IsPriceMatch(Order candidate, Order order) => order.Kind == LimitKinds.Market || candidate.Price <= order.Price;

        protected override Trade CreateTrade(Order candidate, Order order, double amount)
        {
            return new BuyTrade
            {
                Bid = order,
                Ask = candidate,
                Amount = amount
            };
        }

        protected override void ValidateOrder(Order order)
        {
            if (order.Type != SupportedOrderType)
                throw new ArgumentException($"Order type {order.Type} is not supported by {nameof(BuyOrderMatchingStrategy)}");
        }
    }
}