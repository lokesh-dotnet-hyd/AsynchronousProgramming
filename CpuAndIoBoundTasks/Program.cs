using System;
using System.IO;
using System.Numerics;
using System.Threading.Tasks;

namespace CpuAndIoBoundTasks
{
    internal class Program
    {
        static async Task Main()
        {
            string filePath = "data.txt";

            // Ensure file exists
            if (!File.Exists(filePath))
            {
                await File.WriteAllTextAsync(filePath, "Hello, async world!");
                Console.WriteLine("Sample data.txt created.");
            }

            // CPU-bound task: Calculate factorial
            Task<BigInteger> computeTask = Task.Run(() => CalculateFactorial(20));

            // IO-bound task: Read file asynchronously
            Task<string> readTask = File.ReadAllTextAsync(filePath);

            Console.WriteLine("Running CPU-bound and IO-bound tasks concurrently...");

            // Wait for both tasks to complete
            await Task.WhenAll(computeTask, readTask);

            // Display results
            Console.WriteLine($"Factorial of 20: {computeTask.Result}");
            Console.WriteLine($"Content of file: {readTask.Result}");
        }

        // CPU-bound method
        static BigInteger CalculateFactorial(int n)
        {
            BigInteger result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }
    }
}
