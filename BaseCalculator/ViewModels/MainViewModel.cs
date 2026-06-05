using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.ObjectModel;
using BaseCalculator.Models;

using System.Windows.Input;
using BaseCalculator.Commands;
using BaseCalculator.Models;
using BaseCalculator.Services;

using BaseCalculator.Services;
using System.Windows.Input;

namespace BaseCalculator.ViewModels;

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



    private readonly ConverterService _converterService;


    public MainViewModel()
    {
        _converterService = new ConverterService();

        ConvertCommand =
            new RelayCommand(_ => ConvertNumber());

        _fileService = new FileService();

        SaveCommand =
            new RelayCommand(async _ => await SaveAsync());

        LoadCommand =
            new RelayCommand(async _ => await LoadAsync());
    }


    public ICommand ConvertCommand { get; }


    private void ConvertNumber()
    {
        try
        {
            Result =
                _converterService.Convert(
                    InputValue,
                    FromBase,
                    ToBase);

            History.Add(
                new CalculationRecord
                {
                    InputValue = InputValue,
                    FromBase = FromBase,
                    ToBase = ToBase,
                    Result = Result
                });
        }
        catch
        {
            Result = "Ошибка";
        }
    }


    private readonly FileService _fileService;

    public ICommand SaveCommand { get; }

    public ICommand LoadCommand { get; }


private async Task SaveAsync()
    {
        IsLoading = true;

        try
        {
            await Task.Delay(1500);

            await _fileService.SaveAsync(
                History,
                "history.json");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadAsync()
    {
        IsLoading = true;

        try
        {
            await Task.Delay(1500);

            var records =
                await _fileService.LoadAsync(
                    "history.json");

            History.Clear();

            foreach (var record in records)
            {
                History.Add(record);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
}