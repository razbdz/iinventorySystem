namespace InventorySystem
{
    public class BulkItem : Item
    {
        private double PricePerUnit;
        private int Minimum;

        public BulkItem(string name, double pricePerUnit, int minimum) : base(name)
        {
            PricePerUnit = pricePerUnit;
            Minimum = minimum;
        }

        public override double GetPrice()
        {
            return PricePerUnit * Minimum;
        }
    }
}