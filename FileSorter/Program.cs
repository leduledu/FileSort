using FileSorter;
using System.Diagnostics;

namespace FileSorter;

class Program
{    
    static void Main(string[] args)
    {
        
        string solutionRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", ".."));
        string inputDir = Path.Combine(solutionRoot, "Input");
        string outputDir = Path.Combine(solutionRoot, "Output");

        if (!Directory.Exists(inputDir))
        {
            Console.WriteLine($"Error: Input directory '{inputDir}' does not exist.");
            Console.WriteLine("Please create the Input directory and add files to sort.");
            return;
        }

        var inputFiles = Directory.GetFiles(inputDir).ToList();

        if (inputFiles.Count == 0)
        {
            Console.WriteLine($"No files found in '{inputDir}' directory.");
            Console.WriteLine("Please add files to sort in the Input directory.");
            return;
        }

        Console.WriteLine("Available files in Input folder:");
        Console.WriteLine(new string('-', 50));
        for (int i = 0; i < inputFiles.Count; i++)
        {
            var fileInfo = new FileInfo(inputFiles[i]);
            Console.WriteLine($"{i + 1}. {fileInfo.Name} ({fileInfo.Length / (1024.0 * 1024.0):F2} MB)");
        }
        Console.WriteLine(new string('-', 50));

        Console.Write($"\nSelect file to sort (1-{inputFiles.Count}): ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int selection) || selection < 1 || selection > inputFiles.Count)
        {
            Console.WriteLine("Invalid selection. Exiting.");
            return;
        }

        string inputPath = inputFiles[selection - 1];
        string inputFileName = Path.GetFileName(inputPath);
        string outputFileName = $"Sorted_{inputFileName}";

        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, outputFileName);

        // Get file size and determine optimal chunk size
        var selectedFileInfo = new FileInfo(inputPath);
        long fileSizeMB = selectedFileInfo.Length / (1024 * 1024);
        long chunkSizeMB = DetermineOptimalChunkSize(fileSizeMB);

        Console.WriteLine($"\nSelected file: {inputFileName} ({fileSizeMB:N0} MB)");
        Console.WriteLine($"Output file: {outputPath}");
        Console.WriteLine($"Chunk size: {chunkSizeMB} MB (auto-selected based on file size)\n");

        try
        {
            var stopwatch = Stopwatch.StartNew();
            var sorter = new ExternalMergeSort(chunkSizeMB * 1024 * 1024);
            sorter.SortLargeFile(inputPath, outputPath);
            stopwatch.Stop();
            
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("Sorting completed successfully!");
            Console.WriteLine($"Total time: {stopwatch.Elapsed.TotalSeconds:F2} seconds");
            Console.WriteLine($"Total time: {stopwatch.Elapsed:mm\\:ss\\.ff}");
            Console.WriteLine(new string('=', 50));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }

    private static long DetermineOptimalChunkSize(long fileSizeMB)
    {        
        return fileSizeMB switch
        {
            < 1024 => 128,
            < 5120 => 256,
            < 20480 => 512,
            _ => 1024
        };
    }
}
