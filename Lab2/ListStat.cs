public class ListStat
{
    private readonly List<int> values;

    public ListStat(params int[] numbers)
    {
        values = numbers.OrderBy(x => x).ToList();
    }

    public int Maximum() => values.Max();

    public double Median()
    {
        if (values.Count == 0)
            throw new InvalidOperationException("Список пуст.");
        int middle = values.Count / 2;
        if (values.Count % 2 == 1)
            return values[middle];
        return ((double)values[middle - 1] + values[middle]) / 2;
    }

    public double Average(bool skipMin, bool skipMax)
    {
        int start = skipMin ? 1 : 0;
        int end = skipMax ? values.Count - 1 : values.Count;
        return values.Skip(start).Take(end - start).Average();
    }
}
