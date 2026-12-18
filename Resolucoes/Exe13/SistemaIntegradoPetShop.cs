using RedePetShop.Resolucoes.Exe07;
using RedePetShop.Resolucoes.Exe09;
using RedePetShop.Resolucoes.Exe11;
using RedePetShop.Resolucoes.Exe12;
namespace RedePetShop.Resolucoes.Exe13;

public class SistemaIntegradoPetShop
{
    private readonly List<Servico> servicos = [];
    private readonly string caminhoJson;
    private readonly Acoes acoes;

    public event EventHandler<ItemProcessado>? ItemProcessado;

    public SistemaIntegradoPetShop()
    {
        string baseDir = AppContext.BaseDirectory;
        caminhoJson = Path.Combine(baseDir, "servicos_petshop.json");

        string caminhoLog = Path.Combine(baseDir, "acoes.log");

        acoes = new Acoes(caminhoLog);
        ItemProcessado += acoes.RegistrarAcaoNoArquivo;

        ItemProcessado += acoes.IncrementarContadorDoDia;

        SemearDadosIniciais();
    }

    private void SemearDadosIniciais()
    {
        servicos.Add(new ServicoEstetica("Banho e Tosa", "Estetica", 2025, "0000000000001", "Cabine 1", estacaoOcupada: false));
        
        servicos.Add(new ServicoHospedagem("Hospedagem Fim de Semana", "Hospedagem", 2025, "0000000000002", DateTime.Now.AddDays(3), vagasEsgotadas: false));
    }

    public void Executar()
    {
        bool continua = true;

        while (continua)
        {
            Console.WriteLine("\n --- Rede Pet Shops (Sistema Integrado) --- ");
            Console.WriteLine("1 - Cadastrar item (Estetica / Hospedagem)");
            Console.WriteLine("2 - Listar itens disponiveis");
            Console.WriteLine("3 - Registrar ação principal (agendar/atender)");
            Console.WriteLine("4 - Buscar por identificador unico codigo (busca linear)");
            Console.WriteLine("5 - Salvar em JSON");
            Console.WriteLine("6 - Carregar JSON");
            Console.WriteLine("7 - Consultar itens agrupados por categoria (filtro/ordenação)");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma das opções acima: ");

            string opcao = (Console.ReadLine() ?? string.Empty).Trim();

            switch (opcao)
            {
                case "1":
                    CadastrarItem();
                    break;
                case "2":
                    ListarItens();
                    break;
                case "3":
                    RegistrarAcaoPrincipal();

                    break;
                case "4":
                    BuscarLinear();
                    break;

                case "5":
                    ServicosJson.SalvarNoArquivo(caminhoJson, servicos);

                    Console.WriteLine($"Tudo certo!!! Arquivo Salvo em {caminhoJson} ");
                    break;
                case "6":
                    List<Servico> carregados = ServicosJson.CarregarDoArquivo(caminhoJson);

                    servicos.Clear();

                    servicos.AddRange(carregados);

                    Console.WriteLine($"Carregados {servicos.Count} itens de {caminhoJson}");
                    break;


                case "7":
                    Dictionary<string, List<Servico>> grupos = AgruparServicos.AgruparPorCategoria(servicos);
                    AgruparServicos.ExibirContagemConcetracao(grupos);
                    break;

                case "0":
                    continua = false;
                    Console.WriteLine("\n Desenvolvido por: Luiz Filipe Bruck Reis Mattos");
                    Console.WriteLine("Saindo... ");
                    break;
                default:
                    Console.WriteLine("Essa opcao não é valida. Selecione outra");
                    break;
            }
        }
    }

    private void CadastrarItem()
    {
        Console.Write("Qual tipo voce quer cadastra? (1-Estetica / 2 - Hospedagem): ");
        string tipo = Console.ReadLine().Trim();

        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        Console.Write("Categoria: ");

        string categoria = Console.ReadLine();

        Console.Write("Ano de criação: ");
        int.TryParse(Console.ReadLine(), out int ano);
        if (ano == 0) {
            ano = DateTime.Now.Year;
        }

        Console.Write("Código (13 digitios): ");
        string entradaCodigo = Console.ReadLine();

        if (!ControleAgendamento.ValidarCodigoUnico(entradaCodigo, out string codigoValido))
        {
            Console.WriteLine("Codigo invalido, terminando sua tentativa de cadastro");
            return;
        }



        if (tipo == "1")
        {
            Console.Write("\nEstação de atendimento: ");
            string estacao = Console.ReadLine();
            servicos.Add(new ServicoEstetica(nome, categoria, ano, codigoValido, estacao, estacaoOcupada: false));
            
            Console.WriteLine("Serviço de estética cadastrado com sucesso!!!");
        }
        else if (tipo == "2")
        {
            DateTime saida = DateTime.Now.AddDays(1);

            servicos.Add(new ServicoHospedagem(nome, categoria, ano, codigoValido, saida, vagasEsgotadas: false));
            Console.WriteLine("Serviço de hospedagem cadastrado com sucessO!!");
        }
        else
        {
            Console.WriteLine("Erro - tipo invalido");
        }
    }

    private void ListarItens()
    {
        if (servicos.Count == 0)
        {
            Console.WriteLine("Nenhum item cadastrado ate o momento, cadaste um item antes");
            return;
        }

        foreach (Servico servico in servicos)
        {
            Console.WriteLine(servico);

            Console.WriteLine($"  -----> {RevisaoHierarquia.Descrever(servico)}");
            Console.WriteLine($"  ------> {servico.DescreverDisponibilidadeItem()}");
        }
    }

    private void RegistrarAcaoPrincipal()
    {
        Console.Write("Informe o código do item: ");

        string codigo = Console.ReadLine().Trim();

        Servico encontrado = BuscarLinearPorCodigo(codigo);

        if (encontrado is null)
        {
            Console.WriteLine("Não encontramos esse item");
            return;
        }

        try
        {

            if (encontrado is not IAgendavel agendavel || !agendavel.Agendavel())
            {
                throw new AtendimentoJaAgendadoException(encontrado.CodigoServico);
            }



            if (encontrado is ServicoEstetica estetica)
            {
                estetica.EstacaoOcupada = true;
            }
            else if (encontrado is ServicoHospedagem hospedagem)
            {
                hospedagem.VagasEsgotadas = true;
            }



            Console.WriteLine($"Ação principal foi registrada: {encontrado.Nome}");

            ItemProcessado.Invoke(this, new ItemProcessado(encontrado, "AgendamentoRegistrado", DateTime.Now));
        }
        catch (AtendimentoJaAgendadoException ex)
        {
            Console.WriteLine($"Atenção: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Tentativa de acao finalizada");
        }
    }

    private void BuscarLinear()
    {
        Console.Write("Código para busca linear: ");
        string codigo = (Console.ReadLine() ?? string.Empty).Trim();

        Servico? encontrado = BuscarLinearPorCodigo(codigo);
        if (encontrado is null)
        {
            Console.WriteLine("Item não encontrado.");
            return;
        }

        Console.WriteLine($"Encontrado: {encontrado}");
        Console.WriteLine($"Disponibilidade: {encontrado.DescreverDisponibilidadeItem()}");
    }

    private Servico? BuscarLinearPorCodigo(string codigo)
    {
        for (int i = 0; i < servicos.Count; i++)
        {
            if (servicos[i].CodigoServico == codigo)
            {
                return servicos[i];
            }
        }
        return null;
    }
}