using System.Text;
using System.IO;

using LineRecord = System.ValueTuple<long, string>;

namespace FileSorter;

public class ExternalMergeSort
{
    private readonly LineComparer _comparer;
    private readonly long _chunkSizeBytes;

    public ExternalMergeSort(long chunkSizeBytes = 512 * 1024 * 1024)
    {
        _comparer = new LineComparer();
        _chunkSizeBytes = chunkSizeBytes;
    }

    public void SortLargeFile(string inputPath, string outputPath)
    {
        if (!File.Exists(inputPath))
            throw new FileNotFoundException($"Input file not found: {inputPath}");

        Console.WriteLine($"Starting external merge sort...");
        Console.WriteLine($"Input: {inputPath}");
        Console.WriteLine($"Output: {outputPath}");
        Console.WriteLine($"Chunk size: {_chunkSizeBytes / (1024 * 1024)} MB");

        try
        {
            var chunkFiles = ChunkAndSort(inputPath);
            Console.WriteLine($"Created {chunkFiles.Count} sorted chunks");

            MergeChunks(chunkFiles, outputPath);
            Console.WriteLine($"Merge complete. Output written to: {outputPath}");
        }
        finally
        {
            ChunkManager.CleanupTempFiles();
        }
    }

    public List<string> ChunkAndSort(string inputPath)
    {
        var chunkFiles = new List<string>();
        string tempDir = ChunkManager.CreateTempDirectory();
        int chunkIndex = 0;

        using var reader = new StreamReader(inputPath, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: Constants.ReaderBufferSize);
        var currentChunk = new List<LineRecord>();
        long currentChunkSize = 0;

        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            if (!LineParser.ValidateLine(line))
            {
                Console.WriteLine($"Warning: Skipping invalid line: {line.Substring(0, Math.Min(50, line.Length))}...");
                continue;
            }

            var record = LineParser.ParseLine(line);
            long lineSize = System.Text.Encoding.UTF8.GetByteCount(line + Environment.NewLine);

            if (currentChunkSize + lineSize > _chunkSizeBytes && currentChunk.Count > 0)
            {
                string chunkPath = WriteSortedChunk(currentChunk, tempDir, chunkIndex++);
                chunkFiles.Add(chunkPath);
                currentChunk.Clear();
                currentChunkSize = 0;
            }

            currentChunk.Add(record);
            currentChunkSize += lineSize;
        }

        if (currentChunk.Count > 0)
        {
            string chunkPath = WriteSortedChunk(currentChunk, tempDir, chunkIndex++);
            chunkFiles.Add(chunkPath);
        }

        return chunkFiles;
    }

    public void MergeChunks(List<string> chunkFiles, string outputPath)
    {
        if (chunkFiles.Count == 0)
            throw new InvalidOperationException("No chunks to merge");

        MergeStrategy.MergeChunksWithHeap(chunkFiles, outputPath, _comparer);
    }

    private string WriteSortedChunk(List<LineRecord> chunk, string tempDir, int chunkIndex)
    {
        chunk.Sort(_comparer);

        string chunkPath = Path.Combine(tempDir, $"chunk_{chunkIndex:D6}.txt");
        using var writer = new ChunkManager.ChunkWriter(chunkPath);
        foreach (var record in chunk)
        {
            writer.WriteLine(record);
        }
        writer.Flush();

        return chunkPath;
    }
}

