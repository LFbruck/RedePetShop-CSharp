using System.Diagnostics.Contracts;
using RedePetShop.Resolucoes.Exe07;
namespace RedePetShop.Resolucoes.Exe11;

public static class AgruparServicos
{
    public static Dictionary<string, List<Servico>> AgruparPorCategoria(IEnumerable<Servico> servicos)
    {
        var dicionario = new Dictionary<string, List<Servico>>();
        foreach(Servico servico in servicos)
        {
            if(!dicionario.TryGetValue(servico.Categoria, out List<Servico> grupo)){

                grupo = [];
                dicionario[servico.Categoria] = grupo;

                
            }

            grupo.Add(servico);

        }

        return dicionario;

    }

    public static void ExibirContagemConcetracao(Dictionary<string, List<Servico>> dicionario)
    {
        string categoriaMaior = null;
        int maiorQuantidade = -1;

        foreach(KeyValuePair<string, List<Servico>> par in dicionario)
        {
            int quantidade = par.Value.Count;
            Console.WriteLine($"categoria {par.Key}: {quantidade} itens" );


            if(quantidade > maiorQuantidade){
                maiorQuantidade=quantidade;

                categoriaMaior = par.Key;
            }
        }

        if(categoriaMaior is not null)
        {
            Console.WriteLine($"Maior concetração: {categoriaMaior} com {maiorQuantidade} itens.");


        }


    }

    
}