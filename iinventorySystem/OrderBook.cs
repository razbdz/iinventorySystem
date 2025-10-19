using System.Collections.Generic;

namespace InventorySystem
{
    public class OrderBook
    {
        private List<Order> _orders = new List<Order>();

        public void AddOrder(Order order)
        {
            _orders.Add(order);
        }

        public void PrintAllOrders()
        {
            foreach (var order in _orders)
            {
                order.PrintOrder();
                Console.WriteLine();
            }
        }
    }
}