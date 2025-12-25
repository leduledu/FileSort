using FileSorter;
using System.Text;
using TestFileGenerator;
using Xunit;

namespace FileSorter.Tests;

public class ExternalMergeSortTests
{
    [Fact]
    public void SortLargeFile_128MB_ShouldBeSortedLineByLine()
    {
        const double fileSizeMB = 128.0;
        long targetSizeBytes = (long)(fileSizeMB * 1024 * 1024);
        
        string solutionRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", ".."));
        string testDir = Path.Combine(solutionRoot, "TestTemp");
        Directory.CreateDirectory(testDir);
        
        string inputFile = Path.Combine(testDir, $"test_input_128MB_{Guid.NewGuid()}.txt");
        string outputFile = Path.Combine(testDir, $"test_output_128MB_{Guid.NewGuid()}.txt");
        
        try
        {
            var options = new TestFileGenerator.TestFileGenerator.GenerationOptions
            {
                RandomSeed = 42,
                DuplicatePercentage = 25
            };
            
            TestFileGenerator.TestFileGenerator.GenerateTestFile(inputFile, targetSizeBytes, options);
            
            var sorter = new ExternalMergeSort(128 * 1024 * 1024); 
            sorter.SortLargeFile(inputFile, outputFile);
          
            Assert.True(File.Exists(outputFile), "Output file should exist");
            
            VerifyFileIsSorted(outputFile);
        }
        finally
        {
            if (File.Exists(inputFile))
                File.Delete(inputFile);
            if (File.Exists(outputFile))
                File.Delete(outputFile);
        }
    }
    
    private void VerifyFileIsSorted(string filePath)
    {
        var comparer = new LineComparer();
        (long, string)? previousRecord = null;
        long lineNumber = 0;
        
        using var reader = new StreamReader(filePath, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 64 * 1024);
        string? line;
        
        while ((line = reader.ReadLine()) != null)
        {
            lineNumber++;
            
            if (!LineParser.ValidateLine(line))
            {
                Assert.Fail($"Line {lineNumber} is invalid: {line.Substring(0, Math.Min(50, line.Length))}...");
            }
            
            var currentRecord = LineParser.ParseLine(line);
            
            if (previousRecord.HasValue)
            {
                int comparison = comparer.Compare(previousRecord.Value, currentRecord);
                Assert.True(
                    comparison <= 0,
                    $"File is not sorted at line {lineNumber}. " +
                    $"Previous: '{previousRecord.Value.Item1}. {previousRecord.Value.Item2}' " +
                    $"Current: '{currentRecord.Item1}. {currentRecord.Item2}'"
                );
            }
            
            previousRecord = currentRecord;
        }
        
        Assert.True(lineNumber > 0, "File should contain at least one line");
    }
}

