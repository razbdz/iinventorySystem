using System.Collections.Generic;

namespace InventorySystem
{
    public class Order
    {
        public Customer Customer { get; }
        private List<OrderLine> _orderLines = new List<OrderLine>();

        public Order(Customer customer)
        {
            Customer = customer;
        }

        public void AddOrderLine(OrderLine line)
        {
            _orderLines.Add(line);
        }

        public decimal GetTotalOrderPrice()
        {
            decimal total = 0;
            foreach (var line in _orderLines)
            {
                total += (decimal)line.GetTotalPrice();
            }
            return total;
        }

        public void PrintOrder()
        {
            Console.WriteLine($"Ordre til: {Customer.Name}");
            foreach (var line in _orderLines)
            {
                Console.WriteLine($"{line.Quantity} x {line.Item.Name} = {line.GetTotalPrice():C}");
            }
            Console.WriteLine($"Total: {GetTotalOrderPrice():C}");
        }
    }
}
