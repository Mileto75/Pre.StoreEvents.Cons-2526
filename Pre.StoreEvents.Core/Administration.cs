using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pre.StoreEvents.Core
{
    public class Administration
    {
        //contains the eventhandler methods
        //who follow the delegate signature
        public void HandleShortageSupplier(object sender,EventArgs eventArgs)
        {
            Console.WriteLine("Shortage detected!");
        }
        public void HandleShortageTransportation(object sender, EventArgs eventArgs)
        {
            Console.WriteLine("Calling transport!");
        }
        public void HandleExcessProduct(object sender, EventArgs eventArgs)
        {
            Console.WriteLine("Start up discount promotion");
        }
    }
}
