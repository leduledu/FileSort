using System.Text;
using LineRecord = System.ValueTuple<long, string>;

namespace FileSorter;

public static class MergeStrategy
{
    public static void MergeChunksWithHeap(List<string> chunkFilePaths, string outputPath, LineComparer comparer)
    {
        if (chunkFilePaths.Count == 0)
            throw new ArgumentException("No chunk files to merge", nameof(chunkFilePaths));

        if (chunkFilePaths.Count == 1)
        {
            File.Copy(chunkFilePaths[0], outputPath, overwrite: true);
            return;
        }

        var heap = InitializeHeap(chunkFilePaths, comparer);

        // Process merge loop
        ProcessMergeLoop(heap, outputPath, comparer);
    }

    /// <summary>
    /// Initializes the min-heap with the first record from each chunk
    /// </summary>
    private static PriorityQueue<ChunkReaderWrapper, LineRecord> InitializeHeap(
        List<string> chunkFilePaths,
        LineComparer comparer)
    {
        var heap = new PriorityQueue<ChunkReaderWrapper, LineRecord>(
            Comparer<LineRecord>.Create((x, y) => comparer.Compare(x, y)));

        foreach (string chunkPath in chunkFilePaths)
        {
            var reader = new ChunkManager.ChunkReader(chunkPath);
            if (reader.HasNext && reader.Current.HasValue)
            {
                var wrapper = new ChunkReaderWrapper(reader, reader.Current.Value);
                heap.Enqueue(wrapper, reader.Current.Value);
            }
            else
            {
                reader.Dispose();
            }
        }

        return heap;
    }

    /// <summary>
    /// Processes the merge loop, writing sorted records to output
    /// </summary>
    private static void ProcessMergeLoop(
        PriorityQueue<ChunkReaderWrapper, LineRecord> heap,
        string outputPath,
        LineComparer comparer)
    {
        using var writer = new StreamWriter(outputPath, append: false, Encoding.UTF8, bufferSize: Constants.WriterBufferSize);

        while (heap.Count > 0)
        {
            var wrapper = heap.Dequeue();
            var record = wrapper.CurrentRecord;

            // Write the smallest record to output
            writer.WriteLine($"{record.Item1}. {record.Item2}");

            // Read next record from this chunk
            var nextRecord = wrapper.Reader.ReadNext();
            if (wrapper.Reader.HasNext && nextRecord != default)
            {
                wrapper.CurrentRecord = nextRecord;
                heap.Enqueue(wrapper, nextRecord);
            }
            else
            {
                // This chunk is exhausted, dispose the reader
                wrapper.Reader.Dispose();
            }
        }
    }

    /// <summary>
    /// Wrapper class to associate a reader with its current record for the heap
    /// </summary>
    private class ChunkReaderWrapper
    {
        public ChunkManager.ChunkReader Reader { get; }
        public LineRecord CurrentRecord { get; set; }

        public ChunkReaderWrapper(ChunkManager.ChunkReader reader, LineRecord currentRecord)
        {
            Reader = reader;
            CurrentRecord = currentRecord;
        }
    }
}

