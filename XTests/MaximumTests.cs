using Xunit;


public class MaximumTests
{
    [Fact]
    public void NegativeNumbers()
    {
        int result = new ListStat(-7, -2, -8).Maximum();
        Assert.Equal(-2, result);
    }
}
