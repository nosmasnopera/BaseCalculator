using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BaseCalculator.Strategies;

namespace BaseCalculator.Services;

public class ConverterService
{
    public string Convert(
        string value,
        int fromBase,
        int toBase)
    {
        IConversionStrategy strategy =
            fromBase switch
            {
                2 => new BinaryStrategy(),
                8 => new OctalStrategy(),
                10 => new DecimalStrategy(),
                16 => new HexStrategy(),
                _ => throw new NotSupportedException()
            };

        return strategy.Convert(value, toBase);
    }
}