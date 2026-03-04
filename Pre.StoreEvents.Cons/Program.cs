using Pre.StoreEvents.Core;

namespace Pre.StoreEvents.Cons
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Store events simulator..");
            ProductInventory productInventory = new ProductInventory("Thermos");
            //declare handler class
            Administration administration = new Administration();
            //couple classes using delegates
            productInventory.OnShortageHandler += administration.HandleShortageSupplier;
            productInventory.OnShortageHandler += administration.HandleShortageTransportation;
            productInventory.Sell(100);
        }
    }
}
