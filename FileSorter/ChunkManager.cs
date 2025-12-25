using System.Text;
using System.IO;

using LineRecord = System.ValueTuple<long, string>;

namespace FileSorter;

public static class ChunkManager
{
    private static string? _tempDirectory;

    public static string CreateTempDirectory()
    {
        if (_tempDirectory == null)
        {
            _tempDirectory = Path.Combine(Path.GetTempPath(), $"FileSort_{Guid.NewGuid()}");
            Directory.CreateDirectory(_tempDirectory);
        }
        return _tempDirectory;
    }

    public static void CleanupTempFiles()
    {
        if (_tempDirectory != null && Directory.Exists(_tempDirectory))
        {
            try
            {
                Directory.Delete(_tempDirectory, recursive: true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Failed to cleanup temp directory: {ex.Message}");
            }
            finally
            {
                _tempDirectory = null;
            }
        }
    }

    public class ChunkWriter : IDisposable
    {
        private readonly StreamWriter _writer;
        private readonly string _filePath;
        private bool _disposed = false;


        public ChunkWriter(string filePath)
        {
            _filePath = filePath;
            _writer = new StreamWriter(filePath, append: false, Encoding.UTF8, bufferSize: Constants.WriterBufferSize);
        }

        public void WriteLine(LineRecord record)
        {
            _writer.WriteLine($"{record.Item1}. {record.Item2}");
        }

        public void Flush()
        {
            _writer.Flush();
        }

        public string FilePath => _filePath;

        public void Dispose()
        {
            if (!_disposed)
            {
                _writer?.Dispose();
                _disposed = true;
            }
        }
    }

    public class ChunkReader : IDisposable
    {
        private readonly StreamReader _reader;
        private readonly string _filePath;
        private LineRecord? _currentRecord;
        private bool _disposed = false;
        private bool _endOfFile = false;

        public ChunkReader(string filePath)
        {
            _filePath = filePath;
            _reader = new StreamReader(filePath, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: Constants.ReaderBufferSize);
            ReadNext();
        }

        public bool HasNext => !_endOfFile && _currentRecord != null;

        public LineRecord? Current => _currentRecord;

        public LineRecord ReadNext()
        {
            if (_endOfFile)
                return default;

            string? line = _reader.ReadLine();
            if (line == null)
            {
                _endOfFile = true;
                _currentRecord = null;
                return default;
            }

            _currentRecord = LineParser.ParseLine(line);
            return _currentRecord.Value;
        }

        public string FilePath => _filePath;

        public void Dispose()
        {
            if (!_disposed)
            {
                _reader?.Dispose();
                _disposed = true;
            }
        }
    }
}

