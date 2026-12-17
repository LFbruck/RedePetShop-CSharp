namespace RedePetShop.Resolucoes.Exe07;
//comentario: o Is é usado para checagems mais rapida, dentro de uma variavel ou de um condicional, ja o as é usado quando voce vai guardar o tipo em uma varivale que sera usada varias vezes no codigo
public static class ChecagemSubtipo
{
    public static void ExibirEstacaoComIs(Servico servico)
    {
        if (servico is ServicoEstetica estetica)
        {
            Console.WriteLine($"(usando is) Estação de atendimento: {estetica.EstacaoAtendimento}");
        }
        else
        {
            Console.WriteLine($"(usando is)) '{servico.Nome}' não é um serviço de estetica disponivel");
        }
    }
    public static void ExibirEstacaoComAs(Servico servico)
    {
        ServicoEstetica? estetica = servico as ServicoEstetica;
        if (estetica != null)
        {
            Console.WriteLine($"(usando as) Estação de atendimento: {estetica.EstacaoAtendimento}");
        }
        else
        {
            Console.WriteLine($"(usando as) '{servico.Nome}' não é um serviço de estetica disponivel");
        }
    }

    public static void Executar()
    {
        Servico estetica = new ServicoEstetica("Banho e Tosa","Estetica",2025,"1232987890123","Sala 3",estacaoOcupada: false);
        Servico hospedagem = new ServicoHospedagem("Hotel","Hospedagem",2025,"9876543210987",DateTime.Now.AddDays(3),vagasEsgotadas: false);

        Console.WriteLine(estetica);
        Console.WriteLine(estetica.DescreverDisponibilidadeItem());
        ExibirEstacaoComIs(estetica);
        ExibirEstacaoComAs(estetica);
        Console.WriteLine(hospedagem);
        Console.WriteLine(hospedagem.DescreverDisponibilidadeItem());
        ExibirEstacaoComIs(hospedagem);
        ExibirEstacaoComAs(hospedagem);

    
    }
}