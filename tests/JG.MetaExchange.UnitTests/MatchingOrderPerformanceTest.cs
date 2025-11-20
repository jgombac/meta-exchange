using JG.MetaExchange.Core.OrderMatchers;
using JG.MetaExchange.Shared.Entities;
using JG.MetaExchange.Shared.Entities.Trades;
using JG.MetaExchange.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Xunit;

namespace JG.MetaExchange.UnitTests
{
    public class MatchingOrderPerformanceTest
    {
        [Fact]
        public void CompareBuyOrderMatchingStrategyAndStaticBookMatcher_Performance()
        {
            const int sellOrderCount = 100_000;
            const int runs = 10;
            var buyOrder = new Order
            {
                Type = OrderTypes.Buy,
                Price = 100,
                Amount = sellOrderCount
            };

            var asks = new List<Order>();
            for (int i = 0; i < sellOrderCount; i++)
            {
                asks.Add(new Order
                {
                    Type = OrderTypes.Sell,
                    Price = 92 + (i % 10),
                    Amount = 1
                });
            }

            var matcher = new BuyOrderMatchingStrategy();

            long totalStrategyTime = 0;
            long totalStaticTime = 0;
            TradeOrder lastStrategyResult = null!;
            TradeOrder lastStaticResult = null!;

            for (int i = 0; i < runs; i++)
            {
                var orderBookForStrategy = new OrderBook { Asks = [.. asks] };
                var orderBookForStatic = new OrderBook
                {
                    Bids = [new Order { Price = buyOrder.Price, Amount = buyOrder.Amount }],
                    Asks = [.. asks]
                };

                var sw = Stopwatch.StartNew();
                lastStrategyResult = matcher.Match(buyOrder, orderBookForStrategy);
                sw.Stop();
                totalStrategyTime += sw.ElapsedMilliseconds;

                sw.Restart();
                lastStaticResult = StaticBookMatcher.MatchBidsAndAsks(orderBookForStatic);
                sw.Stop();
                totalStaticTime += sw.ElapsedMilliseconds;
            }

            var avgStrategyTime = totalStrategyTime / (double)runs;
            var avgStaticTime = totalStaticTime / (double)runs;

            Console.WriteLine($"BuyOrderMatchingStrategy average: {avgStrategyTime:F2} ms, StaticBookMatcher average: {avgStaticTime:F2} ms");

            Assert.NotEmpty(lastStrategyResult.Trades);
            Assert.NotEmpty(lastStaticResult.Trades);
        }
    }
}
