namespace InventorySystem
{
    public class UnitItem : Item
    {
        private double Price;

        public UnitItem(string name, double price) : base(name)
        {
            Price = price;
        }

        public override double GetPrice()
        {
            return Price;
        }
    }
}
