using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

[TestClass]
public class ConverterTests
{
    [TestMethod]
    public void Do_WhenGreaterThan100_Returns1000()
    {
        Assert.AreEqual(1000, Converter.Do(100.1f));
        Assert.AreEqual(1000, Converter.Do(150.7f));
        Assert.AreEqual(1000, Converter.Do(9999.9f));
    }

    [TestMethod]
    public void Do_WhenBetween0And100Inclusive_ReturnsIntegerPart()
    {
        Assert.AreEqual(0, Converter.Do(0.0f));
        Assert.AreEqual(0, Converter.Do(0.5f));
        Assert.AreEqual(50, Converter.Do(50.3f));
        Assert.AreEqual(99, Converter.Do(99.9f));
        Assert.AreEqual(100, Converter.Do(100.0f));
    }

    [TestMethod]
    public void Do_WhenBetweenMinus100AndZeroExclusive_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => Converter.Do(-0.1f));
        Assert.ThrowsException<ArgumentException>(() => Converter.Do(-50.5f));
        Assert.ThrowsException<ArgumentException>(() => Converter.Do(-100.0f));
    }

    [TestMethod]
    public void Do_WhenBetweenMinus200AndMinus100Exclusive_ReturnsIntegerPartMinus5()
    {

        Assert.AreEqual(-105, Converter.Do(-100.1f));
        Assert.AreEqual(-155, Converter.Do(-150.7f));
        Assert.AreEqual(-204, Converter.Do(-199.9f));
        Assert.AreEqual(-205, Converter.Do(-200.0f));
    }

    [TestMethod]
    public void Do_WhenLessThanMinus200_ReturnsMinus2000()
    {
        Assert.AreEqual(-2000, Converter.Do(-200.1f));
        Assert.AreEqual(-2000, Converter.Do(-9999.9f));
    }
}