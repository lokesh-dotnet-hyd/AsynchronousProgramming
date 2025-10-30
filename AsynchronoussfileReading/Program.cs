using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsynchronoussfileReading
{
    internal class Program
    {
      
            static async Task Main()
            {
                string inputPath = "input.txt";
                string outputPath = "output.txt";

                // If input file doesn't exist, create it with sample content
                if (!File.Exists(inputPath))
                {
                    await File.WriteAllTextAsync(inputPath, "hello async world!");
                    Console.WriteLine("Sample input.txt created.");
                }

                Console.WriteLine("Reading file asynchronously...");

                // Read data asynchronously
                string data = await File.ReadAllTextAsync(inputPath);
                Console.WriteLine($"Original Data: {data}");

                // Process the data (convert to uppercase)
                string processed = data.ToUpper();

                Console.WriteLine("Writing processed data asynchronously...");

                // Write processed data to new file
                await File.WriteAllTextAsync(outputPath, processed);

                Console.WriteLine($"✅ Done! Processed data written to '{outputPath}'.");
            }
        }
    }
