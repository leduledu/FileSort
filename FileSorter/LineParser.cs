namespace FileSorter;

public static class LineParser
{
    public static (long, string) ParseLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            throw new ArgumentException("Line cannot be null or whitespace", nameof(line));

        int dotIndex = line.IndexOf('.');
        if (dotIndex < 0)
            throw new FormatException($"Line does not contain a dot separator: {line}");

        string numberPart = line.Substring(0, dotIndex).Trim();
        if (!long.TryParse(numberPart, out long number))
            throw new FormatException($"Invalid number format: {numberPart}");

        string textPart = line.Substring(dotIndex + 1).TrimStart();

        return (number, textPart);
    }

    public static bool ValidateLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return false;

        int dotIndex = line.IndexOf('.');
        if (dotIndex < 0)
            return false;

        string numberPart = line.Substring(0, dotIndex).Trim();
        if (!long.TryParse(numberPart, out _))
            return false;

        return true;
    }
}

