using RedePetShop.Resolucoes.Exe07;
namespace RedePetShop.Resolucoes.Exe12;

public static class RevisaoHierarquia
{
    public static string Descrever(Servico servico) => servico switch
    {
        ServicoEstetica estet => $"Estetica - Estaçao: {estet.EstacaoAtendimento}",
        ServicoHospedagem hosp => $"Hospedagem - Saida prevista: {hosp.DataPrevistaSaida:dd/MM/yyyy}"
    };

    public static void Executar()
    {
        List<Servico> servicos =
        [
            new ServicoEstetica("Banho", "Estetica", 2025, "0000000000001", "Cabine 1"),
            new ServicoHospedagem("Diaria", "Hospedagem", 2025, "0000000000003", DateTime.Now.AddDays(2))
        ];



        foreach (Servico s in servicos)
        {

            Console.WriteLine($"{s.Nome} -> {Descrever(s)}");
        }

        
    }
}