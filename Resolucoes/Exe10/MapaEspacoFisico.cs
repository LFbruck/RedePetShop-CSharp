using System.ComponentModel;
using System.Runtime.InteropServices;

namespace RedePetShop.Resolucoes.Ex10;
public class MapaEspacoFisico
{
    private static string[,] CriarMapaEspaco()
    {
        string[,] espaco = new string[3,4];
        espaco[0, 1] = "1111111111111";
        espaco[1, 0] = "2222222222222";
        espaco[1, 3] = "3333333333333";
        espaco[2, 2] = "4444444444444";
        
        return espaco;
    }
    public static(bool Enocntrado, int Corredor, int Posicao) BuscarIdentificador(string[,] espaco, string codigoBuscado)
    {
        if (string.IsNullOrWhiteSpace(codigoBuscado))
        {
            return (false,-1,-1);
        }

        string alvo = codigoBuscado.Trim();
        int totalCorredores = espaco.GetLength(0);
        int totalPosicoes=espaco.GetLength(1);

        for(int corredor = 0; corredor< totalCorredores; corredor += 1)
        {
            for(int posicao = 0; posicao <totalPosicoes; posicao += 1)
            {
                if(espaco[corredor,posicao] == alvo)
                {
                    return (true,corredor, posicao);
                }
            }
        }


        return (false,-1,-1);
    }


    public static void ExibirMapa(string[,] espaco)
    {
        int totalCorredores = espaco.GetLength(0);
        int totalPosicoes = espaco.GetLength(1);

        Console.WriteLine(" Espaço fisico (corredores x posicoes) ----");
        for(int corredor = 0; corredor<totalCorredores; corredor += 1)
        {
            List<string> linha = [];


            for(int psoicao = 0; psoicao < totalPosicoes; psoicao += 1)
            {
                string valor = espaco[corredor,psoicao];
                linha.Add(string.IsNullOrWhiteSpace(valor)? "(Disponivel)" : $"({valor})");
            }

            Console.WriteLine($"Corredor: {corredor}-> {string.Join(" ", linha)}");
        }
    }

    public static void Executar()
    {
        string[,] espaco = CriarMapaEspaco();
        ExibirMapa(espaco);

        string[] consultas = ["2222222222222", "3333333333333", "6666666666666"];
        foreach(string codigo in consultas)
        {
            var resultado = BuscarIdentificador(espaco,codigo);


            if (resultado.Enocntrado)
            {
                Console.WriteLine($"Identificador:{codigo} enconteradp no corredor: {resultado.Corredor} e na posição: {resultado.Posicao}");
            }
            else
            {
                Console.WriteLine($"Identifcador: {codigo} não foi encontrado no mapda de espaço fisicio");
            }
        }

    }
}