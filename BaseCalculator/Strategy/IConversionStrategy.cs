using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseCalculator.Strategies;

public interface IConversionStrategy
{
    string Convert(string value, int targetBase);
}
