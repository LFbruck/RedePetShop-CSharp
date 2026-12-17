using System.ComponentModel;
using System.Runtime.CompilerServices;
using RedePetShop.Resolucoes.Exe07;
using RedePetShop.Resolucoes.Exe08;
namespace RedePetShop.Resolucoes.Exe08;

public class AgendaServicos
{
    public static void Executar(){

        List<Servico> servicos = [
        new ServicoEstetica("Banho","estetica",2025,"0000000000001", "Cabine 1", estacaoOcupada: false),
        new ServicoEstetica("Tosa","estetica",2026,"0000000000002", "Cabine 2", estacaoOcupada: true),
        new ServicoHospedagem("Diaria","Hospedagem",2025,"0000000000003", DateTime.Now.AddDays(2), vagasEsgotadas: false)];
    

    
    foreach (Servico servico in servicos)
    {
        Console.WriteLine(servico);
        Console.WriteLine($"--> {servico.DescreverDisponibilidadeItem()}");
        if(servico is IAgendavel agendavel){
            Console.WriteLine($"-- Disponivel para agendar?: {(agendavel.Agendavel() ? "Sim": "não")}");
        }
        

        
    }
    Action<Servico> qaundoFicarIndisponivel = NotificarDisponibilidade.NotificaIndisponibilidade;
    NotificarDisponibilidade.VerificarDisponibilidade(servicos, qaundoFicarIndisponivel);
    }
}
