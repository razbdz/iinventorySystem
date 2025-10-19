namespace InventorySystem
{
    public abstract class Item
    {
        public string Name { get; }

        protected Item(string name)
        {
            Name = name;
        }

        public abstract double GetPrice(); // 👈 Denne gør det muligt for OrderLine at virke
    }
}
