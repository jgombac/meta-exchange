using JG.MetaExchange.Core.Interfaces;
using JG.MetaExchange.Core.OrderMatchers;
using JG.MetaExchange.Shared.Entities;
using JG.MetaExchange.Shared.Entities.Trades;
using JG.MetaExchange.Shared.Enums;

namespace JG.MetaExchange.UnitTests
{
    public class SellOrderMatchingStrategyTests
    {
        private readonly IOrderMatchingStrategy Matcher = new SellOrderMatchingStrategy();

        [Fact]
        public void MatchSellOrder_ShouldReturnTrades()
        {
            var sellOrder = new Order
            {
                Type = OrderTypes.Sell,
                Price = 90,
                Amount = 10
            };

            var bids = new List<Order> {
                new() { Type = OrderTypes.Buy, Price = 100, Amount = 5 }, // Will be consumed fully
                new() { Type = OrderTypes.Buy, Price = 95, Amount = 9 },  // Will be consumed partially
                new() { Type = OrderTypes.Buy, Price = 85, Amount = 10 }  // Will be ignored
            };

            var orderBook = new OrderBook
            {
                Bids = bids
            };

            var result = Matcher.Match(sellOrder, orderBook);

            Assert.NotNull(result);
            Assert.Equal(2, result.Trades.Count);
            Assert.All(result.Trades, trade => Assert.True(trade is SellTrade));

            Assert.Equal(5, result.Trades[0].Amount);
            Assert.Equal(100, result.Trades[0].Price);
            Assert.Equal(bids[0], result.Trades[0].Bid);
            Assert.Equal(sellOrder, result.Trades[0].Ask);

            Assert.Equal(5, result.Trades[1].Amount);
            Assert.Equal(95, result.Trades[1].Price);
            Assert.Equal(bids[1], result.Trades[1].Bid);
            Assert.Equal(sellOrder, result.Trades[1].Ask);

            Assert.Equal(sellOrder.Amount, result.Trades.Sum(x => x.Amount)); // Sell order fully matched
        }

        [Fact]
        public void MatchSellOrder_LargeSpread_ShouldReturnEmptyTrades()
        {
            var sellOrder = new Order
            {
                Type = OrderTypes.Sell,
                Price = 100, // Higher ask than any bid
                Amount = 10
            };

            var bids = new List<Order> {
                new() { Type = OrderTypes.Buy, Price = 99, Amount = 10 },
                new() { Type = OrderTypes.Buy, Price = 95, Amount = 9 },
                new() { Type = OrderTypes.Buy, Price = 90, Amount = 5 }
            };

            var orderBook = new OrderBook
            {
                Bids = bids
            };

            var result = Matcher.Match(sellOrder, orderBook);

            Assert.NotNull(result);
            Assert.Empty(result.Trades);
        }

        [Fact]
        public void MatchSellOrder_LargeVolume_ShouldReturnPartialTrade()
        {
            var sellOrder = new Order
            {
                Type = OrderTypes.Sell,
                Price = 90,
                Amount = 20 // Larger volume than available bids (within price constraint)
            };

            var bids = new List<Order> {
                new() { Type = OrderTypes.Buy, Price = 100, Amount = 5 }, // Will be consumed fully
                new() { Type = OrderTypes.Buy, Price = 95, Amount = 9 },  // Will be consumed fully
                new() { Type = OrderTypes.Buy, Price = 85, Amount = 10 }  // Bid price too low
            };

            var orderBook = new OrderBook
            {
                Bids = bids
            };

            var result = Matcher.Match(sellOrder, orderBook);

            Assert.NotNull(result);
            Assert.Equal(2, result.Trades.Count);

            Assert.Equal(5, result.Trades[0].Amount);
            Assert.Equal(100, result.Trades[0].Price);
            Assert.Equal(bids[0], result.Trades[0].Bid);
            Assert.Equal(sellOrder, result.Trades[0].Ask);

            Assert.Equal(9, result.Trades[1].Amount);
            Assert.Equal(95, result.Trades[1].Price);
            Assert.Equal(bids[1], result.Trades[1].Bid);
            Assert.Equal(sellOrder, result.Trades[1].Ask);

            Assert.Equal(14, result.Trades.Sum(x => x.Amount)); // Sell order partially matched
        }

        [Fact]
        public void MatchSellOrder_NoBids_ShouldReturnEmptyTrades()
        {
            var sellOrder = new Order
            {
                Type = OrderTypes.Sell,
                Price = 90,
                Amount = 10
            };

            var result = Matcher.Match(sellOrder, new OrderBook());

            Assert.NotNull(result);
            Assert.Empty(result.Trades);
        }

        [Fact]
        public void MatchSellOrder_WrongType_ShouldThrowException()
        {
            var sellOrder = new Order
            {
                Type = OrderTypes.Buy,
                Price = 90,
                Amount = 10
            };

            Assert.Throws<ArgumentException>(() => Matcher.Match(sellOrder, new OrderBook()));
        }
    }
}