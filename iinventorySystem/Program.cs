using System;
using InventorySystem;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Inventory inventory = new Inventory();

            inventory.AddItem(new BulkItem("Servo motor", 400, 5));
            inventory.AddItem(new UnitItem("PLC module", 899));
            inventory.AddItem(new BulkItem("Hydraulic pump", 1250, 2));

            Console.WriteLine("Lageret er nu klar:");
            inventory.PrintInventory();

            Console.Write("Vil du afgive en ordre? (ja/nej): ");
            string svar = Console.ReadLine()?.ToLower();

            if (svar == "ja")
            {
                var customer = new Customer("Razi");
                var order = new Order(customer);
                order.AddOrderLine(new OrderLine(new UnitItem("PLC module", 899), 1));
                order.AddOrderLine(new OrderLine(new BulkItem("Servo motor", 400, 5), 2));

                var orderBook = new OrderBook();
                orderBook.AddOrder(order);

                Console.WriteLine();
                orderBook.PrintAllOrders();
            }
            else
            {
                Console.WriteLine("Ingen ordre blev afgivet.");
            }
        }
    }
}