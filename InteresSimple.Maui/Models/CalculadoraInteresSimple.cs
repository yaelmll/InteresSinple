namespace InteresSimple.Maui.Models;

public static class CalculadoraInteresSimple
{
    public static decimal CalcularInteresDelPeriodo(decimal capital, decimal tasaAnualPorcentaje, decimal anios)
    {
        decimal tasa = tasaAnualPorcentaje / 100m;
        return capital * tasa * anios;
    }

    public static decimal CalcularImporteTotalPagado(decimal capital, decimal tasaAnualPorcentaje, decimal anios)
    {
        return capital + CalcularInteresDelPeriodo(capital, tasaAnualPorcentaje, anios);
    }
}