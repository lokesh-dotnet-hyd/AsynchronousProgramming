using System;
using System.IO;
using System.Threading.Tasks;

namespace AsynchronousFileReading
{
    internal class Program
    {
        static async Task Main()
        {
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.txt");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.txt");

            try
            {
                // Create input file if it doesn't exist
                if (!File.Exists(inputPath))
                {
                    await File.WriteAllTextAsync(inputPath, "hello async world!");
                    Console.WriteLine("Sample input.txt created.");
                }

                Console.WriteLine("Reading file asynchronously...");

                // Read data asynchronously
                string data = await File.ReadAllTextAsync(inputPath);
                Console.WriteLine($"Original Data: {data}");

                // Process the data
                string processed = data.ToUpper();

                Console.WriteLine("Writing processed data asynchronously...");

                // Write processed data asynchronously
                await File.WriteAllTextAsync(outputPath, processed);

                Console.WriteLine($"✅ Done! Processed data written to '{outputPath}'.");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"File not found: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Access denied: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Something went wrong: {ex.Message}");
            }
        }
    }
}
