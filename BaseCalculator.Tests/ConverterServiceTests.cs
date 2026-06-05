using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseCalculator.Services;

namespace BaseCalculator.Tests;

[TestClass]
public class ConverterServiceTests
{
    [TestMethod]
    public void DecimalToBinary()
    {
        var service =
            new ConverterService();

        var result =
            service.Convert(
                "15",
                10,
                2);

        Assert.AreEqual(
            "1111",
            result);
    }

    [TestMethod]
    public void BinaryToDecimal()
    {
        var service =
            new ConverterService();

        var result =
            service.Convert(
                "1111",
                2,
                10);

        Assert.AreEqual(
            "15",
            result);
    }

    [TestMethod]
    public void DecimalToHex()
    {
        var service =
            new ConverterService();

        var result =
            service.Convert(
                "255",
                10,
                16);

        Assert.AreEqual(
            "FF",
            result);
    }
}



