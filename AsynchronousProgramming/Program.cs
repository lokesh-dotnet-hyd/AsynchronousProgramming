using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsyncWhenAllDemo  
{
    internal class Program
    {
        static async Task Main()
        {
            Console.WriteLine("Fetching data from multiple sources...");

            await Task.WhenAll(GetUsersAsync(), GetOrdersAsync(), GetProductsAsync());

            Console.WriteLine("All data fetched!");
        }

        static async Task GetUsersAsync()
        {
            await Task.Delay(2000);
            Console.WriteLine("Users data fetched!");
        }

        static async Task GetOrdersAsync()
        {
            await Task.Delay(3000);
            Console.WriteLine("Orders data fetched!");
        }

        static async Task GetProductsAsync()
        {
            await Task.Delay(1000);
            Console.WriteLine("Products data fetched!");
        }
    }
}
