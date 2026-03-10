using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pre.StoreEvents.Core
{
    //Blueprint of a method == Interface for classes
    public delegate void ShortageHandler(object sender, EventArgs eventArgs);
    public delegate void ExcessHandler(object sender, EventArgs eventArgs);
    public class ProductInventory
    {
        //declare delegate type
        public event ShortageHandler OnShortageHandler;
        public event ExcessHandler OnExcessHandler;
        public string Name { get; }
        public int ItemsInStock { get; private set; }

        public ProductInventory(string name)
        {
            Name = name;
            ItemsInStock = 100;
        }

        public int Sell(int amount)
        {
            if(ItemsInStock <= amount)
            {
                //raise(trigger) the event
                OnShortageHandler.Invoke(this, EventArgs.Empty);
            }
            ItemsInStock = Math.Max(0, ItemsInStock - amount);
            return ItemsInStock;
        }
        public int Buy(int amount)
        {
            ItemsInStock += amount;
            //check if product overstock
            if(ItemsInStock >= 50)
                OnExcessHandler.Invoke(this, EventArgs.Empty);
            return ItemsInStock;
        }
    }
}
