using RedePetShop.Resolucoes.Exe07;
namespace RedePetShop.Resolucoes.Exe08;
public class NotificarIndisponibilidade
{
    public static void NotificaIndisponibilidade(Servico servico)
    {
        Console.WriteLine($"Atencão! Servico indisponivel: {servico.Nome} - {servico.Categoria} _> {servico.DescreverDisponibilidadeItem()}");
        
    }
}