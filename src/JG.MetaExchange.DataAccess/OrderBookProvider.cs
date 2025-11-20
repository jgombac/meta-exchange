using JG.MetaExchange.Shared.Entities;
using System.Data;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace JG.MetaExchange.DataAccess
{
    public class OrderBookProvider(int numLines) : IOrderBookProvider
    {
        private static readonly string StaticData = Assembly.GetExecutingAssembly()
            .GetManifestResourceNames()
            .FirstOrDefault(name => name.EndsWith("order_books_data.json")) ?? string.Empty;

        public IReadOnlyList<OrderBook> OrderBooks { get; } = LoadOrderBooks(StaticData, numLines);
        public OrderBook OrderBook => OrderBooks.Count > 0 ? OrderBooks[0] : throw new DataException("No order books available");

        private static List<OrderBook> LoadOrderBooks(string filePath, int numLines)
        {
            var orderBooks = new List<OrderBook>();
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(filePath) ?? throw new DataException("Could not load order books data.");
            using var streamReader = new StreamReader(stream);
            string? line;
            var readLines = 0;

            var options = new JsonSerializerOptions
            {
                Converters = { new JsonStringEnumConverter() }
            };

            while (readLines < numLines && (line = streamReader.ReadLine()) != null)
            {
                var parts = line.Split('\t');
                if (parts.Length < 2)
                    continue;

                var ordersString = parts[1];
                var raw = JsonSerializer.Deserialize<OrderBookRaw>(ordersString, options);

                if (raw != null)
                {
                    var orderBook = new OrderBook
                    {
                        Bids = raw.Bids?.ConvertAll(x => x.Order).OrderByDescending(x => x.Price).ToList() ?? [],
                        Asks = raw.Asks?.ConvertAll(x => x.Order).OrderBy(x => x.Price).ToList() ?? []
                    };
                    orderBooks.Add(orderBook);
                }

                readLines++;
            }

            return orderBooks;
        }
    }

    public class OrderBookRaw
    {
        public string AcqTime { get; set; } = string.Empty;
        public List<OrderWrapper> Bids { get; set; } = [];
        public List<OrderWrapper> Asks { get; set; } = [];
    }

    public class OrderWrapper
    {
        public Order Order { get; set; } = new();
    }
}