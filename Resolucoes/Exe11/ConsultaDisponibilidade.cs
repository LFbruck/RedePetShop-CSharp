using RedePetShop.Resolucoes.Exe07;
namespace RedePetShop.Resolucoes.Exe11;


public enum EstadoDisponibilidade
{
    Disponivel,
    Indisponivel,
    NaoEncontrado
}
public record ResultadoDisponibilidade(string CodigoConsultado,EstadoDisponibilidade Estado,string NomeServico,string Detalhe);
public static class ConsultaDisponibilidade
{
    public static ResultadoDisponibilidade BuscarPorCodigo(IEnumerable<Servico> servicos, string codigoBuscado)
    {
        string alvoBuscado = codigoBuscado.Trim();

        foreach (Servico servico in servicos)
        {


            if (servico.CodigoServico == alvoBuscado)
            {
                bool podeAgendar = servico is IAgendavel agendavel && agendavel.Agendavel();
                EstadoDisponibilidade estado = podeAgendar? EstadoDisponibilidade.Disponivel: EstadoDisponibilidade.Indisponivel;

                return new ResultadoDisponibilidade(alvoBuscado,estado,servico.Nome,servico.DescreverDisponibilidadeItem());
            }
        }

    return new ResultadoDisponibilidade(alvoBuscado,EstadoDisponibilidade.NaoEncontrado,null,"Não temos nenhum servico com esse identificador cadastrado");
    }

    public static string FormatarMensagem(ResultadoDisponibilidade resultado) => resultado switch
    {
        { Estado: EstadoDisponibilidade.Disponivel } retorno =>$"Disponivel! {retorno.NomeServico} ({retorno.CodigoConsultado}) —- {retorno.Detalhe}",{ Estado: EstadoDisponibilidade.Indisponivel } retorno =>
        $"Indiponivel - {retorno.NomeServico} ({retorno.CodigoConsultado}) —- {retorno.Detalhe}",{ Estado: EstadoDisponibilidade.NaoEncontrado } retorno =>
        $"Erro não encontardo ->  Código: {retorno.CodigoConsultado} —- {retorno.Detalhe}"};
    
}