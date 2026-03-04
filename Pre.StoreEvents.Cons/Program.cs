using Pre.StoreEvents.Core;

namespace Pre.StoreEvents.Cons
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Store events simulator..");
            ProductInventory productInventory = new ProductInventory("Thermos");
        }
    }
}
