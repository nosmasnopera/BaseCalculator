using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseCalculator.Strategies;

public class HexStrategy : IConversionStrategy
{
    public string Convert(string value, int targetBase)
    {
        int decimalValue = System.Convert.ToInt32(value, 16);

        return targetBase switch
        {
            2 => System.Convert.ToString(decimalValue, 2)!,
            8 => System.Convert.ToString(decimalValue, 8)!,
            10 => decimalValue.ToString(),
            16 => value.ToUpper(),
            _ => throw new NotSupportedException()
        };
    }
}
