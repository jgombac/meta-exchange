using JG.MetaExchange.Core.Interfaces;
using JG.MetaExchange.Core.OrderMatchers;
using JG.MetaExchange.Shared.Entities;
using JG.MetaExchange.Shared.Entities.Trades;
using JG.MetaExchange.Shared.Enums;

namespace JG.MetaExchange.UnitTests
{
    public class BuyOrderMatchingStrategyTests
    {
        private readonly IOrderMatchingStrategy Matcher = new BuyOrderMatchingStrategy();

        [Fact]
        public void MatchBuyOrder_ShouldReturnTrades()
        {
            var buyOrder = new Order
            {
                Type = OrderTypes.Buy,
                Price = 100,
                Amount = 10
            };

            var asks = new List<Order> {
                new() { Type = OrderTypes.Sell, Price = 90, Amount = 5 }, // Will be consumed fully
                new() { Type = OrderTypes.Sell, Price = 95, Amount = 9 }, // Will be consumed partially
                new() { Type = OrderTypes.Sell, Price = 105, Amount = 10 } // Will be ignored
            };

            var orderBook = new OrderBook
            {
                Asks = asks
            };

            var result = Matcher.Match(buyOrder, orderBook);

            Assert.NotNull(result);
            Assert.Equal(2, result.Trades.Count);
            Assert.All(result.Trades, trade => Assert.True(trade is BuyTrade));

            Assert.Equal(5, result.Trades[0].Amount);
            Assert.Equal(90, result.Trades[0].Price);
            Assert.Equal(buyOrder, result.Trades[0].Bid);
            Assert.Equal(asks[0], result.Trades[0].Ask);

            Assert.Equal(5, result.Trades[1].Amount);
            Assert.Equal(95, result.Trades[1].Price);
            Assert.Equal(buyOrder, result.Trades[1].Bid);
            Assert.Equal(asks[1], result.Trades[1].Ask);

            Assert.Equal(buyOrder.Amount, result.Trades.Sum(x => x.Amount)); // Buy order fully matched
        }

        [Fact]
        public void MatchBuyOrder_LargeSpread_ShouldReturnEmptyTrades()
        {
            var buyOrder = new Order
            {
                Type = OrderTypes.Buy,
                Price = 80, // Lower bid than any ask
                Amount = 10
            };

            var asks = new List<Order> {
                new() { Type = OrderTypes.Sell, Price = 90, Amount = 5 },
                new() { Type = OrderTypes.Sell, Price = 95, Amount = 9 },
                new() { Type = OrderTypes.Sell, Price = 105, Amount = 10 }
            };

            var orderBook = new OrderBook
            {
                Asks = asks
            };

            var result = Matcher.Match(buyOrder, orderBook);

            Assert.NotNull(result);
            Assert.Empty(result.Trades);
        }

        [Fact]
        public void MatchBuyOrder_LargeVolume_ShouldReturnPartialTrade()
        {
            var buyOrder = new Order
            {
                Type = OrderTypes.Buy,
                Price = 100,
                Amount = 20 // Larger volume than available asks (within price constraint)
            };

            var asks = new List<Order> {
                new() { Type = OrderTypes.Sell, Price = 90, Amount = 5 }, // Will be consumed fully
                new() { Type = OrderTypes.Sell, Price = 95, Amount = 9 }, // Will be consumed fully
                new() { Type = OrderTypes.Sell, Price = 105, Amount = 10 } // Ask price too high
            };

            var orderBook = new OrderBook
            {
                Asks = asks
            };

            var result = Matcher.Match(buyOrder, orderBook);

            Assert.NotNull(result);
            Assert.Equal(2, result.Trades.Count);

            Assert.Equal(5, result.Trades[0].Amount);
            Assert.Equal(90, result.Trades[0].Price);
            Assert.Equal(buyOrder, result.Trades[0].Bid);
            Assert.Equal(asks[0], result.Trades[0].Ask);

            Assert.Equal(9, result.Trades[1].Amount);
            Assert.Equal(95, result.Trades[1].Price);
            Assert.Equal(buyOrder, result.Trades[1].Bid);
            Assert.Equal(asks[1], result.Trades[1].Ask);

            Assert.Equal(14, result.Trades.Sum(x => x.Amount)); // Buy order partially matched
        }

        [Fact]
        public void MatchBuyOrder_NoAsks_ShouldReturnEmptyTrades()
        {
            var buyOrder = new Order
            {
                Type = OrderTypes.Buy,
                Price = 80,
                Amount = 10
            };

            var result = Matcher.Match(buyOrder, new OrderBook());

            Assert.NotNull(result);
            Assert.Empty(result.Trades);
        }

        [Fact]
        public void MatchBuyOrder_WrongType_ShouldThrowException()
        {
            var buyOrder = new Order
            {
                Type = OrderTypes.Sell,
                Price = 80,
                Amount = 10
            };

            Assert.Throws<ArgumentException>(() => Matcher.Match(buyOrder, new OrderBook()));
        }
    }
}
