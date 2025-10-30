using System;
using System.Threading.Tasks;

namespace ResponsiveConsoleApp
{
    internal class Program
    {
        static async Task Main()
        {
            Console.WriteLine("Starting long-running operation...");

            // Start the long-running process asynchronously
            Task processingTask = ProcessDataAsync();

            Console.WriteLine("You can still type while processing...");

            // Simulate main thread doing other work (reading user input)
            while (!processingTask.IsCompleted)
            {
                if (Console.KeyAvailable)
                {
                    string input = Console.ReadLine();
                    Console.WriteLine($"You typed: {input}");
                }

                // Small delay to prevent busy-waiting
                await Task.Delay(200);
            }

            // Wait for the processing task to complete
            await processingTask;

            Console.WriteLine("Long-running operation completed!");
        }

        // Simulated long-running operation
        static async Task ProcessDataAsync()
        {
           await Task.Delay(10000);
        }
    }
}
