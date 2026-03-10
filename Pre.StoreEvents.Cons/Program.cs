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
            productInventory.OnExcessHandler += administration.HandleExcessProduct;
            //simulate buy and sells
            Simulate(productInventory);
        }
        static void Simulate(ProductInventory productInventory) 
        {
            Random random = new Random();
            var randomNumber = 0;
            for (int i = 0; i < 15; i++) 
            {
                randomNumber = random.Next(50,100);
                productInventory.Sell(randomNumber);
                randomNumber = random.Next(50, 80);
                productInventory.Buy(randomNumber);
                Console.WriteLine($"{productInventory.ItemsInStock} remaining");
            }
        }
    }
}
