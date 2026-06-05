using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BaseCalculator.Models;
using BaseCalculator.Services;

namespace BaseCalculator.Tests;

[TestClass]
public class FileServiceTests
{
    [TestMethod]
    public async Task SaveAndLoad()
    {
        var service =
            new FileService();

        string path =
            "test.json";

        var data =
            new List<CalculationRecord>
            {
                new()
                {
                    InputValue = "15",
                    FromBase = 10,
                    ToBase = 2,
                    Result = "1111"
                }
            };

        await service.SaveAsync(
            data,
            path);

        var loaded =
            await service.LoadAsync(
                path);

        Assert.AreEqual(
            1,
            loaded.Count);

        File.Delete(path);
    }
}


