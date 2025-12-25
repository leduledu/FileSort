using TestFileGenerator;

Console.Write("Enter file size in MB: ");
if (!double.TryParse(Console.ReadLine(), out double fileSizeMB) || fileSizeMB <= 0)
{
    Console.WriteLine("Invalid file size. Please enter a positive number.");
    return;
}

long targetSizeBytes = (long)(fileSizeMB * 1024 * 1024);

string solutionRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", ".."));
string outputDir = Path.Combine(solutionRoot, "Input");
Directory.CreateDirectory(outputDir);

string outputFileName = Path.Combine(outputDir, $"test_file_{fileSizeMB}MB.txt");

Console.WriteLine($"Generating file: {outputFileName}");
Console.WriteLine($"Target size: {fileSizeMB:F2} MB ({targetSizeBytes:N0} bytes)");

Random random = new Random();
int duplicatePercentage = random.Next(20, 31);

var options = new TestFileGenerator.TestFileGenerator.GenerationOptions
{
    DuplicatePercentage = duplicatePercentage,
    ProgressCallback = (lineCount, currentSize, targetSize) =>
    {
        double progressMB = currentSize / (1024.0 * 1024.0);
        Console.Write($"\rProgress: {progressMB:F2} MB / {fileSizeMB:F2} MB ({lineCount:N0} lines)");
    }
};

var result = TestFileGenerator.TestFileGenerator.GenerateTestFile(outputFileName, targetSizeBytes, options);

Console.WriteLine($"\n\nFile generation complete!");
Console.WriteLine($"File: {outputFileName}");
Console.WriteLine($"Final size: {result.FinalSizeBytes / (1024.0 * 1024.0):F2} MB");
Console.WriteLine($"Total lines: {result.TotalLines:N0}");
Console.WriteLine($"Unique strings: {result.UniqueStrings:N0}");
Console.WriteLine($"Duplicate strings: {result.DuplicateStrings:N0}");
Console.WriteLine($"Duplicate percentage: {(result.DuplicateStrings * 100.0 / result.TotalLines):F1}%");
