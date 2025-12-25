using LineRecord = System.ValueTuple<long, string>;

namespace FileSorter;

public class LineComparer : IComparer<LineRecord>
{
    public int Compare(LineRecord x, LineRecord y)
    {
        int textCompare = CompareStrings(x.Item2, y.Item2);
        if (textCompare != 0)
            return textCompare;

        return CompareNumbers(x.Item1, y.Item1);
    }

    public static int CompareStrings(string s1, string s2)
    {
        return string.CompareOrdinal(s1, s2);
    }

    public static int CompareNumbers(long n1, long n2)
    {
        return n1.CompareTo(n2);
    }
}

