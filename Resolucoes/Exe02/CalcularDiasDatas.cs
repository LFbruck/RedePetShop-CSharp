using System.Globalization;

namespace RedePetShop.Resolucoes.Exe02;

public static class CalcularDiasDatas
{
    public static void Executar()
    {
        

        int diaInicio = 3;

        int diaAtual = 11;
        int diferencasDias = diaAtual - diaInicio;
        bool umSemana = diferencasDias >= 7;
        Console.WriteLine($"Dias que passaram: {diferencasDias} - Diferença de dias foi >= a uma semana: {umSemana}");
    }
}