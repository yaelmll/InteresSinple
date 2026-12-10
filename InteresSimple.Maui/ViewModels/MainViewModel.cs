using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteresSimple.Maui.Models;

namespace InteresSimple.Maui.ViewModels;

public partial class MainViewModel : ObservableObject
{
    // Entradas
    [ObservableProperty]
    private string montoInicial = string.Empty;

    [ObservableProperty]
    private string tasaInteres = string.Empty;

    [ObservableProperty]
    private string duracionAnios = string.Empty;

    // Salidas
    [ObservableProperty]
    private string interesDelPeriodo = string.Empty;

    [ObservableProperty]
    private string importeTotal = string.Empty;

    [RelayCommand]
    private void Calcular()
    {
        var cultura = CultureInfo.CurrentCulture;

        if (!decimal.TryParse(MontoInicial, NumberStyles.Number, cultura, out decimal capital) ||
            !decimal.TryParse(TasaInteres, NumberStyles.Number, cultura, out decimal tasa) ||
            !decimal.TryParse(DuracionAnios, NumberStyles.Number, cultura, out decimal anios))
        {
            InteresDelPeriodo = string.Empty;
            ImporteTotal = string.Empty;
            return;
        }

        InteresDelPeriodo = CalculadoraInteresSimple
            .CalcularInteresDelPeriodo(capital, tasa, anios).ToString("C2", cultura);
        ImporteTotal = CalculadoraInteresSimple
            .CalcularImporteTotalPagado(capital, tasa, anios).ToString("C2", cultura);
    }

    [RelayCommand]
    private void Limpiar()
    {
        MontoInicial = string.Empty;
        TasaInteres = string.Empty;
        DuracionAnios = string.Empty;
        InteresDelPeriodo = string.Empty;
        ImporteTotal = string.Empty;
    }
}