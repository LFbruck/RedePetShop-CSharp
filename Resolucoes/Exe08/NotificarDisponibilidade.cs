using RedePetShop.Resolucoes.Exe07;
namespace RedePetShop.Resolucoes.Exe08;
public class NotificarDisponibilidade
{
    public static void NotificaIndisponibilidade(Servico servico)
    {
        Console.WriteLine($"Atencão! Servico indisponivel: {servico.Nome} - {servico.Categoria} _> {servico.DescreverDisponibilidadeItem()}");

    }
    public static void VerificarDisponibilidade(IEnumerable<Servico> servicos, Action<Servico>? onIndisponivel)
    {
        

        foreach(Servico servico in servicos)
        {
            bool disponivel = servico is IAgendavel agendavel && agendavel.Agendavel();

            if (!disponivel)
            {
                onIndisponivel?.Invoke(servico);
            }
    }
    }
}