using RedePetShop.Resolucoes.Exe07;
namespace RedePetShop.Resolucoes.Exe11;

public static class ExecucaoExe11
{
    public static void Executar()
    {
        List<Servico> DadosInicio =[new ServicoEstetica("Tosa Higienica", "Estetica", 2024, "0000000000002", "Cabine 2", estacaoOcupada: true),new ServicoEstetica("Banho ", "Estetica", 2022, "0000000000001", "Cabine 1", estacaoOcupada: false),new ServicoEstetica("Hidratacao Pelo", "Estetica", 2025, "0000000000004", "Cabine 3", estacaoOcupada: false),new ServicoHospedagem("Hospedagem Fim de Semana", "Hospedagem", 2023, "0000000000003", DateTime.Now.AddDays(3), vagasEsgotadas: false)];

        string caminhoJson = Path.Combine(AppContext.BaseDirectory, "servicos_petshop.json");


        ServicosJson.SalvarNoArquivo(caminhoJson, DadosInicio);

        List<Servico> servicos = ServicosJson.CarregarDoArquivo(caminhoJson);

        Console.WriteLine($"\nQuantidade serviços recarregados do json; {servicos.Count} serviços ");
        Dictionary<string, List<Servico>> porCategoria = AgruparServicos.AgruparPorCategoria(servicos);

        AgruparServicos.ExibirContagemConcetracao(porCategoria);
        Console.WriteLine("\nConsulta de disponibilidade : ");
        foreach (string codigo in new[] { "0000000000001", "0000000000002", "9999999999999" })
        {
            ResultadoDisponibilidade consulta = ConsultaDisponibilidade.BuscarPorCodigo(servicos, codigo);
            Console.WriteLine(ConsultaDisponibilidade.FormatarMensagem(consulta));
        }

        Console.WriteLine("\n Filtro por Ctageorias / Ordem por ano de criaçnao / Resumo ");

        Func<Servico, bool> filtroEstetica = servico  => servico.Categoria.Equals("Estetica", StringComparison.OrdinalIgnoreCase);
        Action<Servico> imprimirResumo = servico => Console.WriteLine($"->{servico.AnoCriacao} {servico.Nome} Codigo:{servico.CodigoServico}) -> {servico.DescreverDisponibilidadeItem()}");

        List<Servico> filtrados = servicos.Where(filtroEstetica).ToList();

        filtrados.Sort((a, b) => a.AnoCriacao.CompareTo(b.AnoCriacao));

        foreach (Servico item in filtrados)
        {
            imprimirResumo(item);
        }
    }
} 