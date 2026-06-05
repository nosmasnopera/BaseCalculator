using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseCalculator.Strategies;

public class DecimalStrategy : IConversionStrategy
{
    public string Convert(string value, int targetBase)
    {
        int decimalValue = int.Parse(value);

        return targetBase switch
        {
            2 => System.Convert.ToString(decimalValue, 2)!,
            8 => System.Convert.ToString(decimalValue, 8)!,
            10 => value,
            16 => System.Convert.ToString(decimalValue, 16)!.ToUpper(),
            _ => throw new NotSupportedException()
        };
    }
}
