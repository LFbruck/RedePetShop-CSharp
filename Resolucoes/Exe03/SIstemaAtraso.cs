namespace RedePetShop.Resolucoes.Exe03;

public static class SistemaAtraso
{
    public static void Executar()
    {
        int diasAtraso;
        int quantidadeAtrasos;
        Console.WriteLine("Informe os dias de atraso: ");
        String entrada1 = Console.ReadLine();
        diasAtraso = int.Parse(entrada1);

        Console.WriteLine("Informe a quantidade de atrasos: ");
        String entrada2 = Console.ReadLine();
        quantidadeAtrasos = int.Parse(entrada2);

    }
}