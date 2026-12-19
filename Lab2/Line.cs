public static class Line
{
    public static string Align(string text, int width)
    {
        if (width < 0)
            throw new ArgumentOutOfRangeException(nameof(width));

        string[] words = text.Split((char[])null,
            StringSplitOptions.RemoveEmptyEntries);
        string line = string.Join(" ", words);
        if (line.Length >= width)
            return line;
        if (words.Length < 2)
            return line.PadRight(width);

        int gaps = words.Length - 1;
        int extra = width - line.Length;
        string result = words[0];
        for (int i = 0; i < gaps; i++)
        {
            int spaces = 1 + extra / gaps;
            if (i < extra % gaps)
                spaces++;
            result += new string(' ', spaces) + words[i + 1];
        }
        return result;
    }
}
