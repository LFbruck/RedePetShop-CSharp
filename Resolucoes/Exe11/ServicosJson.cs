
using RedePetShop.Resolucoes.Exe07;

using System.Text.Json;
namespace RedePetShop.Resolucoes.Exe11;
public record RegistroServicoJson(
    string Tipo,
    string Nome,
    string Categoria,
    int AnoCriacao,
    string CodigoServico,
    string? EstacaoAtendimento,
    bool EstacaoOcupada,
    DateTime? DataPrevistaSaida,
    bool VagasEsgotadas
);

public static class ServicosJson
{
    private static readonly JsonSerializerOptions  OpcoesJson = new()
    {
        WriteIndented = true
    };
    public static void SalvarNoArquivo(string caminhoArquivo, IEnumerable<Servico> servicos)
    {
        List<RegistroServicoJson> registros = [];

        foreach (Servico servico in servicos)
        {
            if (servico is ServicoEstetica estetica)
            {
                registros.Add(new RegistroServicoJson(nameof(ServicoEstetica),estetica.Nome,estetica.Categoria,estetica.AnoCriacao,estetica.CodigoServico,estetica.EstacaoAtendimento,estetica.EstacaoOcupada,null,false));
                }else if(servico is ServicoHospedagem hospedagem){

                    registros.Add(new RegistroServicoJson(nameof(ServicoHospedagem),hospedagem.Nome,hospedagem.Categoria,hospedagem.AnoCriacao,hospedagem.CodigoServico,null,false,hospedagem.DataPrevistaSaida,hospedagem.VagasEsgotadas));
                
            }
        }

        using FileStream stream = new(caminhoArquivo, FileMode.Create, FileAccess.Write, FileShare.None);
        JsonSerializer.Serialize(stream, registros, OpcoesJson);
    }

    

    public static List<Servico> CarregarDeArquivo(string caminhoArquivo)
    {
        using FileStream stream = new(caminhoArquivo, FileMode.Open, FileAccess.Read, FileShare.Read);
        List<RegistroServicoJson>? registros = JsonSerializer.Deserialize<List<RegistroServicoJson>>(stream, OpcoesJson);

        List<Servico> servicosReconstruidos = [];




        if (registros is null)
        {
            return servicosReconstruidos;
        }


        foreach (RegistroServicoJson item in registros)
        {
            if (item.Tipo == nameof(ServicoEstetica))
            {
                servicosReconstruidos.Add(new ServicoEstetica(item.Nome,item.Categoria,item.AnoCriacao,item.CodigoServico,item.EstacaoAtendimento ?? "Estacao padrao",item.EstacaoOcupada));
            }
            else if (item.Tipo == nameof(ServicoHospedagem))
            {
                servicosReconstruidos.Add(new ServicoHospedagem(item.Nome,item.Categoria,item.AnoCriacao,item.CodigoServico,item.DataPrevistaSaida ?? DateTime.Now.AddDays(1),item.VagasEsgotadas));
            }
        }

        return servicosReconstruidos;
    }

}