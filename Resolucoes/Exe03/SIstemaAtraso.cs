namespace RedePetShop.Resolucoes.Exe03;

public static class SistemaAtraso
{
    public static void Executar()
    {
        int diasAtraso;
        int quantidadeAtrasos;
        String entrada1 = Console.ReadLine("Informe os dias de atraso: ");
        diasAtraso = int.TryParse(entrada1);

        String entrada2 = Console.ReadLine("Informe a quantidade de atrasos: ");
        quantidadeAtrasos = int.TryParse(entrada2);

    }
}