using JG.MetaExchange.Core.OrderMatchers;
using JG.MetaExchange.DataAccess;

class Program
{
    static async Task Main(string[] args)
    {

        int n = args.Length > 0 ? int.Parse(args[0]) : 10;
        var orderBookProvider = new OrderBookProvider(n);
        var index = 1;

        foreach (var orderBook in orderBookProvider.OrderBooks)
        {
            var tradeOrder = StaticBookMatcher.MatchBidsAndAsks(orderBook);
            if (tradeOrder.Trades.Count == 0)
            {
                Console.WriteLine($"No trades could be matched for Order Book no: {index++}");
                continue;
            }
            foreach (var trade in tradeOrder.Trades)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"Buy Order: {trade.Bid}, Sell Order: {trade.Ask}");
            }

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Total volume: {tradeOrder.TotalAmount}, Total price: {tradeOrder.TotalPrice}");
            Console.WriteLine("--------------------------------------------------");
        }
    }
}
