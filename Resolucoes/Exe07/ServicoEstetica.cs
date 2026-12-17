namespace RedePetShop.Resolucoes.Exe07;

public class ServicoEstetica : Servico, IAgendavel
{
    public string EstacaoAtendimento {get;set;  }
    public bool EstacaoOcupada{set;get;}
    public ServicoEstetica(string nome, string categoria, int anoCriacao, string codigoServico, string estacaoAtendimento, bool estacaoOcupada = false): base(nome, categoria, anoCriacao, codigoServico)
    {
        EstacaoAtendimento = estacaoAtendimento;
        EstacaoOcupada=estacaoOcupada;
    }

    public bool Agendavel()
    {
        return !EstacaoOcupada;
    }

    public override string DescreverDisponibilidadeItem()
    {
         if (Agendavel())
        {
           return $"A estação {EstacaoAtendimento} esta livre para agendamento";
        }
        else
        {
           return $"A estação {EstacaoAtendimento} esta indisponivel para agendamento";
        }
    }
    
}