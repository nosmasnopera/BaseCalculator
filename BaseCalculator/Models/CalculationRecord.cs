using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//models
namespace BaseCalculator.Models;

public class CalculationRecord
{
    public string InputValue { get; set; } = string.Empty;

    public int FromBase { get; set; }

    public int ToBase { get; set; }

    public string Result { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
