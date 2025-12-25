using System.Text;

namespace TestFileGenerator;

public static class TestFileGenerator
{
    public class GenerationOptions
    {
        public int? RandomSeed { get; set; }
        public int DuplicatePercentage { get; set; } = 25;
        public Action<long, long, long>? ProgressCallback { get; set; }
        public int ProgressInterval { get; set; } = 10000;
    }

    public class GenerationResult
    {
        public long TotalLines { get; set; }
        public long UniqueStrings { get; set; }
        public long DuplicateStrings { get; set; }
        public long FinalSizeBytes { get; set; }
    }

    public static GenerationResult GenerateTestFile(
        string filePath,
        long targetSizeBytes,
        GenerationOptions? options = null)
    {
        options ??= new GenerationOptions();
        
        Random random = options.RandomSeed.HasValue 
            ? new Random(options.RandomSeed.Value) 
            : new Random();
        
        const int POOL_SIZE = 10000;
        string[] duplicateStringPool = new string[POOL_SIZE];
        int poolIndex = 0;
        int poolCount = 0;
        
        long currentSize = 0;
        long lineCount = 0;
        int duplicateCount = 0;
        int uniqueCount = 0;
        
        const int BUFFER_SIZE = 64 * 1024;
        
        using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, BUFFER_SIZE))
        using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8, BUFFER_SIZE))
        {
            while (currentSize < targetSizeBytes)
            {
                string line;
                bool shouldCreateDuplicate = random.Next(100) < options.DuplicatePercentage && poolCount > 0;
                
                if (shouldCreateDuplicate)
                {
                    string duplicateString = duplicateStringPool[random.Next(poolCount)];
                    int number = random.Next(1, 1000001);
                    line = $"{number}. {duplicateString}";
                    duplicateCount++;
                }
                else
                {
                    int wordLength = random.Next(3, 51);
                    string uniqueString = GenerateRandomString(random, wordLength);
                    int number = random.Next(1, 1000001);
                    line = $"{number}. {uniqueString}";
                    uniqueCount++;
                    
                    duplicateStringPool[poolIndex] = uniqueString;
                    poolIndex = (poolIndex + 1) % POOL_SIZE;
                    if (poolCount < POOL_SIZE)
                        poolCount++;
                }
                
                writer.WriteLine(line);
                currentSize += Encoding.UTF8.GetByteCount(line + Environment.NewLine);
                lineCount++;
                
                if (options.ProgressCallback != null && lineCount % options.ProgressInterval == 0)
                {
                    options.ProgressCallback(lineCount, currentSize, targetSizeBytes);
                }
            }
        }
        
        return new GenerationResult
        {
            TotalLines = lineCount,
            UniqueStrings = uniqueCount,
            DuplicateStrings = duplicateCount,
            FinalSizeBytes = currentSize
        };
    }
    
    private static string GenerateRandomString(Random random, int length)
    {
        const string chars = " ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz ";
        int charsLength = chars.Length;
        
        char[] result = new char[length];
        for (int i = 0; i < length; i++)
        {
            result[i] = chars[random.Next(charsLength)];
        }
        return new string(result);
    }
}

