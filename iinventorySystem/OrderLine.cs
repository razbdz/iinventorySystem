namespace InventorySystem
{
    public class OrderLine
    {
        public Item Item { get; }        // Den vare kunden bestiller
        public int Quantity { get; }     // Hvor mange af varen

        public OrderLine(Item item, int quantity)
        {
            Item = item;
            Quantity = quantity;
        }

        public double GetTotalPrice()
        {
            return Item.GetPrice() * Quantity;
        }
    }
}

