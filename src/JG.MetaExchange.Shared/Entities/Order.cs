using JG.MetaExchange.Shared.Enums;

namespace JG.MetaExchange.Shared.Entities
{
    public class Order
    {
        public double Amount { get; set; }
        public double Price { get; set; }
        public OrderTypes Type { get; set; }
        public LimitKinds Kind { get; set; }

        public override string ToString()
        {
            return $"Order(Price: {Price}, Amount: {Amount}, Kind: {Kind})";
        }
    }
}
