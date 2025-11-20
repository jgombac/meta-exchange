using JG.MetaExchange.Shared.Entities;
using JG.MetaExchange.Shared.Entities.Trades;

namespace JG.MetaExchange.Core.OrderMatchers
{
    public class StaticBookMatcher
    {
        public static TradeOrder MatchBidsAndAsks(OrderBook orderBook)
        {
            var tradeOrder = new TradeOrder();
            int bidIndex = 0, askIndex = 0;
            double bidRemaining = orderBook.Bids.Count > 0 ? orderBook.Bids[0].Amount : 0;
            double askRemaining = orderBook.Asks.Count > 0 ? orderBook.Asks[0].Amount : 0;

            while (bidIndex < orderBook.Bids.Count && askIndex < orderBook.Asks.Count)
            {
                var bid = orderBook.Bids[bidIndex];
                var ask = orderBook.Asks[askIndex];

                if (bid.Price < ask.Price)
                    break;

                // Use local remaining amounts
                var tradeAmount = Math.Min(bidRemaining, askRemaining);

                tradeOrder.Trades.Add(new StaticTrade
                {
                    Bid = new Order { Amount = bid.Amount, Price = bid.Price, Type = bid.Type },
                    Ask = new Order { Amount = ask.Amount, Price = ask.Price, Type = ask.Type },
                    Amount = tradeAmount
                });

                bidRemaining -= tradeAmount;
                askRemaining -= tradeAmount;

                if (bidRemaining == 0)
                {
                    bidIndex++;
                    bidRemaining = bidIndex < orderBook.Bids.Count ? orderBook.Bids[bidIndex].Amount : 0;
                }
                if (askRemaining == 0)
                {
                    askIndex++;
                    askRemaining = askIndex < orderBook.Asks.Count ? orderBook.Asks[askIndex].Amount : 0;
                }
            }

            return tradeOrder;
        }
    }
}
