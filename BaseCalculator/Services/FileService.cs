using BaseCalculator.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BaseCalculator.Services;

public class FileService
{
    public async Task SaveAsync(
        IEnumerable<CalculationRecord> history,
        string path)
    {
        using FileStream stream =
            File.Create(path);

        await JsonSerializer.SerializeAsync(
            stream,
            history,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });
    }

    public async Task<List<CalculationRecord>> LoadAsync(
        string path)
    {
        if (!File.Exists(path))
            return new List<CalculationRecord>();

        using FileStream stream =
            File.OpenRead(path);

        var result =
            await JsonSerializer.DeserializeAsync<
                List<CalculationRecord>>(stream);

        return result ?? new List<CalculationRecord>();
    }
}





