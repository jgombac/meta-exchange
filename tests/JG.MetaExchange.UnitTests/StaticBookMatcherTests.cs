using System;
using System.Collections.Generic;
using System.Text;
using JG.MetaExchange.Core.OrderMatchers;
using JG.MetaExchange.Shared.Entities;
using JG.MetaExchange.Shared.Entities.Trades;
using Xunit;

namespace JG.MetaExchange.UnitTests
{
    public class StaticBookMatcherTests
    {
        [Fact]
        public void MatchBidsAndAsks_FullyMatchedOrders_ReturnsTrades()
        {
            var orderBook = new OrderBook
            {
                Bids = new List<Order>
                {
                    new() { Price = 100, Amount = 5 },
                    new() { Price = 95, Amount = 5 }
                },
                Asks = new List<Order>
                {
                    new() { Price = 90, Amount = 5 },
                    new() { Price = 95, Amount = 5 }
                }
            };

            var trades = StaticBookMatcher.MatchBidsAndAsks(orderBook);

            Assert.NotNull(trades);
            Assert.Equal(2, trades.Trades.Count);
            Assert.All(trades.Trades, t => Assert.IsType<StaticTrade>(t));
            Assert.Equal(5, trades.Trades[0].Amount);
            Assert.Equal(100, trades.Trades[0].Bid.Price);
            Assert.Equal(90, trades.Trades[0].Ask.Price);
            Assert.Equal(5, trades.Trades[1].Amount);
            Assert.Equal(95, trades.Trades[1].Bid.Price);
            Assert.Equal(95, trades.Trades[1].Ask.Price);
        }

        [Fact]
        public void MatchBidsAndAsks_PartialMatch_ReturnsSingleTrade()
        {
            var orderBook = new OrderBook
            {
                Bids = new List<Order>
                {
                    new() { Price = 100, Amount = 3 }
                },
                Asks = new List<Order>
                {
                    new() { Price = 90, Amount = 5 }
                }
            };

            var trades = StaticBookMatcher.MatchBidsAndAsks(orderBook);

            Assert.NotNull(trades);
            Assert.Single(trades.Trades);
            Assert.Equal(3, trades.Trades[0].Amount);
            Assert.Equal(100, trades.Trades[0].Bid.Price);
            Assert.Equal(90, trades.Trades[0].Ask.Price);
        }

        [Fact]
        public void MatchBidsAndAsks_NoMatch_ReturnsEmptyList()
        {
            var orderBook = new OrderBook
            {
                Bids = new List<Order>
                {
                    new() { Price = 80, Amount = 5 }
                },
                Asks = new List<Order>
                {
                    new() { Price = 90, Amount = 5 }
                }
            };

            var trades = StaticBookMatcher.MatchBidsAndAsks(orderBook);

            Assert.NotNull(trades);
            Assert.Empty(trades.Trades);
        }

        [Fact]
        public void MatchBidsAndAsks_EmptyOrderBook_ReturnsEmptyList()
        {
            var orderBook = new OrderBook();

            var trades = StaticBookMatcher.MatchBidsAndAsks(orderBook);

            Assert.NotNull(trades);
            Assert.Empty(trades.Trades);
        }
    }
}
