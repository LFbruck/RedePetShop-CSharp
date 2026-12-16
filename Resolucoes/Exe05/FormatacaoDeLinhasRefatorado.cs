namespace RedePetShop.Resolucoes.Exe04;
    
public static class FormatacaoDeLinhasRefatorado
{
    public static void Executar()
    {   
        String entrada = "";
        while(true)
        {
            Console.WriteLine("Digite os dados que deseja inserir ");
            Console.WriteLine("exemplo: (Nome do animal;Categoria do Serviço;Ano de Criação;Codigo(AA000)) ");
            Console.WriteLine("Pressione ENTER para encerrar a operação.");
            entrada = Console.ReadLine();
            if(string.IsNullOrWhiteSpace(entrada))
            {
                break;
            }
           
            if (entrada.Split(';').Length < 4)
            {
                Console.WriteLine("Erro: o linha deve conter 4 campos.");
                continue;
            }

            var dadosColetados= TratarLinha(entrada);

            Console.WriteLine("\nExemplo de sobrecargas:");
            Console.WriteLine("sem codigo: " +FormatarResumo(dadosColetados.Nome, dadosColetados.Categoria, dadosColetados.AnoCriacao, dadosColetados.CodigoServico));
            Console.WriteLine("Com codigo: " + FormatarResumo(dadosColetados.Nome, dadosColetados.Categoria, dadosColetados.AnoCriacao, dadosColetados.CodigoServico, incluirCodigo: true));


    
            
        }while(entrada!=null);
    }

    public static (string Nome, string Categoria, string AnoCriacao, string CodigoServico) TratarLinha(string linha)
    {
        string[] partes = linha.Split(';');

        string nome = partes[0].Trim();

        string categoria = partes[1].Trim();
        string anoCriacao = partes[2].Trim();
        string codigoServico = partes[3].Trim();
        return (nome,categoria,anoCriacao,codigoServico);
        
    }
    public static string FormatarResumo(string nome, string categoria, string anoCriacao, string codigoServico)
    {
        return $"Servico: {nome} -- Categoria {categoria} -- Ano Criaçao: {anoCriacao}";
    }
   public static string FormatarResumo(string nome, string categoria, string anoCriacao, string codigoServico, bool incluirCodigo)
    {
        if (incluirCodigo)
        {
            return $"Servico: {nome} -- Categoria {categoria} -- Ano Criaçao: {anoCriacao} -- codigo: {codigoServico}";
        }

        return FormatarResumo(nome, categoria, anoCriacao, codigoServico);
    }
}