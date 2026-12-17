namespace RedePetShop.Resolucoes.Exe07;

public static class ChecagemSubtipo
{
    public static void ExibirEstacaoComIs(Servico servico)
    {
        if (servico is ServicoEstetica estetica)
        {
            Console.WriteLine($"[is] Estação de atendimento: {estetica.EstacaoAtendimento}");
        }
        else
        {
            Console.WriteLine($"[is] '{servico.Nome}' não é um serviço de estética.");
        }
    }

    // Versão 2: operador 'as' + checagem de null
    public static void ExibirEstacaoComAs(Servico servico)
    {
        ServicoEstetica? estetica = servico as ServicoEstetica;
        if (estetica != null)
        {
            Console.WriteLine($"[as] Estação de atendimento: {estetica.EstacaoAtendimento}");
        }
        else
        {
            Console.WriteLine($"[as] '{servico.Nome}' não é um serviço de estética.");
        }
    }

    public static void Executar()
    {
        Servico estetica = new ServicoEstetica(
            "Banho e Tosa",
            "Estética",
            2025,
            "1234567890123",
            "Corredor A - Posição 01",
            estacaoOcupada: false);

        Servico hospedagem = new ServicoHospedagem(
            "Hotelzinho Canino",
            "Hospedagem",
            2025,
            "9876543210987",
            DateTime.Now.AddDays(3),
            vagasEsgotadas: false);

        Console.WriteLine(estetica);
        Console.WriteLine(estetica.DescreverDisponibilidade());
        ExibirEstacaoComIs(estetica);
        ExibirEstacaoComAs(estetica);

        Console.WriteLine(hospedagem);
        Console.WriteLine(hospedagem.DescreverDisponibilidade());
        ExibirEstacaoComIs(hospedagem);
        ExibirEstacaoComAs(hospedagem);

        // O padrão 'is' costuma ser mais legível quando você já quer testar e declarar a variável tipada direto na condição do if,
        // enquanto 'as' com checagem de null fica mais legível quando você quer guardar a referência convertida numa variável para reutilizar em vários pontos.
    }
}