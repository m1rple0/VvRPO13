using NUnit.Framework;

public class LineTests
{
    [TestCase("А Б", 5, "А   Б")]
    [TestCase("а б в", 8, "а   б  в")]
    [TestCase("  один   два ", 8, "один два")]
    [TestCase("слово", 8, "слово   ")]
    [TestCase("  ", 3, "   ")]
    [TestCase("дом сад", 4, "дом сад")]
    [TestCase("a\tb c", 7, "a  b  c")]
    public void AlignWords(string input, int width, string expected)
    {
        Assert.That(Line.Align(input, width), Is.EqualTo(expected));
    }

    [Test]
    public void NegativeWidth()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Line.Align("abc", -1));
    }
}
