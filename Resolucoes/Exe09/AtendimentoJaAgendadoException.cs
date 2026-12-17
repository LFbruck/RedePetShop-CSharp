using System.Xml.Serialization;

namespace RedePetShop.Resolucoes.Exe09;
    
public class AtendimentoJaAgendadoException : Exception
{
    public string CodigoIdentificacao{get;}
    public AtendimentoJaAgendadoException(string codigoIdentificacao):base($"O atendimento de codigo: {codigoIdentificacao} já foi reservado e não pode ser reservado novamente nesse momento" ){

        CodigoIdentificacao = codigoIdentificacao;
    }
    public AtendimentoJaAgendadoException(string codigoIdentificacao, Exception innerException)
    :base($"O atendimento de codigo: {codigoIdentificacao} já foi reservado e não pode ser reservado novamente nesse momento", innerException )
    {
        CodigoIdentificacao = codigoIdentificacao;
    }
}