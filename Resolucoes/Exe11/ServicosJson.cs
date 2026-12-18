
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

    

    

}