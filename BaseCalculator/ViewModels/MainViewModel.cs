using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.ObjectModel;
using BaseCalculator.Models;

namespace BaseCalculator.ViewModels;
//main
public class MainViewModel : BaseViewModel
{
    private string _inputValue = string.Empty;

    private int _fromBase = 10;

    private int _toBase = 2;

    private string _result = string.Empty;

    private bool _isLoading;

    public string InputValue
    {
        get => _inputValue;
        set
        {
            _inputValue = value;
            OnPropertyChanged();
        }
    }

    public int FromBase
    {
        get => _fromBase;
        set
        {
            _fromBase = value;
            OnPropertyChanged();
        }
    }

    public int ToBase
    {
        get => _toBase;
        set
        {
            _toBase = value;
            OnPropertyChanged();
        }
    }

    public string Result
    {
        get => _result;
        set
        {
            _result = value;
            OnPropertyChanged();
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<CalculationRecord> History { get; set; }
        = new();

    public List<int> Bases { get; } =
    [
        2,
        8,
        10,
        16
    ];
}