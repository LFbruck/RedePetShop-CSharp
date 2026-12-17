using System.Collections.Specialized;
using Microsoft.Win32.SafeHandles;

namespace RedePetShop.Resolucoes.Exe07;

public class ServicoHospedagem : Servico, IAgendavel
{
    public DateTime DataPrevistaSaida{get;set;}
    public bool VagasEsgotadas{get;set;}

    public ServicoHospedagem( string nome,string categoria, int anoCriacao, string codigoServico, DateTime dataPrevista, bool vagasEsgotadas = false): base(nome, categoria, anoCriacao, codigoServico)
    {
        DataPrevistaSaida = dataPrevista;
        VagasEsgotadas = vagasEsgotadas;
    }

    public bool Agendavel()
    {
        bool prazoValido = DataPrevistaSaida > DateTime.Now;

        return prazoValido && !VagasEsgotadas;
    }
    public override string DescreverDisponibilidadeItem()
    {
        if(DataPrevistaSaida <= DateTime.Now)
        {
            return $"Prazo para hospedagem expirado a saida estava prevista para: {DataPrevistaSaida:dd/MM/yyyy}";

        }

        if (VagasEsgotadas)
        {
            return "Todas as nossas vagas estão esgotadas no momento!";
        }

        return $"Temos vaga disponivel, com a saida prevista para: {DataPrevistaSaida:dd/MM/yyyy}";
    }
}