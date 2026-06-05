using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseCalculator.Strategies;

public class BinaryStrategy : IConversionStrategy
{
    public string Convert(string value, int targetBase)
    {
        int decimalValue = System.Convert.ToInt32(value, 2);

        return targetBase switch
        {
            2 => value,
            8 => System.Convert.ToString(decimalValue, 8)!,
            10 => decimalValue.ToString(),
            16 => System.Convert.ToString(decimalValue, 16)!.ToUpper(),
            _ => throw new NotSupportedException()
        };
    }
}
