using System.ComponentModel;

namespace RedePetShop.Resolucoes.Ex10;
public class MapaEspacoFisico
{
    private static string[,] CriarMapaEspaco()
    {
        string[,] espaco = new string[3,4];
        espaco[0, 1] = "0000000000001";
        espaco[1, 0] = "0000000000002";
        espaco[1, 3] = "0000000000003";
        espaco[2, 2] = "0000000000004";
    }
}