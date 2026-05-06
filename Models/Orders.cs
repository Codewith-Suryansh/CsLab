namespace CSLabProject.Models
{
    public class Orders
    {
        public int OrderId { get; set; }
        public string OrderType { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public virtual decimal CalculateTotal()
        {
            return Items.Sum(x => x.Price * x.Quantity);
        }
    }
}
