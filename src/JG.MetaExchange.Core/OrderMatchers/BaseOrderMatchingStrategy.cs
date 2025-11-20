using JG.MetaExchange.Core.Interfaces;
using JG.MetaExchange.Shared.Entities;
using JG.MetaExchange.Shared.Entities.Trades;
using JG.MetaExchange.Shared.Enums;

namespace JG.MetaExchange.Core.OrderMatchers
{
    public abstract class BaseOrderMatchingStrategy : IOrderMatchingStrategy
    {
        #region Abstractions
        public abstract OrderTypes SupportedOrderType { get; }

        /// <summary>
        /// Gets the list of orders (asks/bids) to execute against
        /// </summary>
        /// <param name="orderBook"></param>
        /// <returns></returns>
        protected abstract List<Order> GetCandidateOrders(OrderBook orderBook);

        /// <summary>
        /// Checks if price limits intersect
        /// </summary>
        /// <param name="candidate"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        protected abstract bool IsPriceMatch(Order candidate, Order order);

        /// <summary>
        /// Creates a derived trade
        /// </summary>
        /// <param name="candidate"></param>
        /// <param name="order"></param>
        /// <param name="amount"></param>
        /// <returns></returns>
        protected abstract Trade CreateTrade(Order candidate, Order order, double amount);

        /// <summary>
        /// Validates order type before matching
        /// </summary>
        /// <param name="order"></param>
        protected abstract void ValidateOrder(Order order);
        #endregion

        public TradeOrder Match(Order order, OrderBook orderBook)
        {
            ValidateOrder(order);

            var tradeOrder = new TradeOrder();
            var fulfilledAmount = 0d;

            foreach (var candidate in GetCandidateOrders(orderBook))
            {
                if (!IsPriceMatch(candidate, order))
                    break;

                var remainingAmount = order.Amount - fulfilledAmount;
                var tradeAmount = Math.Min(candidate.Amount, remainingAmount);

                tradeOrder.Trades.Add(CreateTrade(candidate, order, tradeAmount));
                fulfilledAmount += tradeAmount;

                if (fulfilledAmount == order.Amount)
                    break;
            }

            return tradeOrder;
        }
    }
}