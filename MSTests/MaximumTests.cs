using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class MaximumTests
{
    [TestMethod]
    public void NegativeNumbers()
    {
        int result = new ListStat(-7, -2, -8).Maximum();
        Assert.AreEqual(-2, result);
    }
}
