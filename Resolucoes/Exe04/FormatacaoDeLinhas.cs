namespace RedePetShop.Resolucoes.Exe04;
    
public static class FormatacaoDeLinha
{
    public static void Executar()
    {   
        String entrada = "";
        do
        {
            Console.WriteLine("Digite os dados que deseja inserir ");
            Console.WriteLine("exemplo: (Nome do Serviço;Categoria do Serviço;Ano de Criação;Codigo(AA000)) ");
            Console.WriteLine("Pressione ENTER para encerrar a operação.");
            entrada = Console.ReadLine();
            if(entrada == "")
            {
                break;
            }
            

            String[] partes = entrada.Split(";");
            if(partes.Length < 4)
            {
                Console.WriteLine("Erro: o linha deve conter 4 campos.");
                continue;
            }

            String nome = partes[0].Trim();
            String categoria = partes[1].Trim();
            String anoCriacao = partes[2].Trim();
            String codigo = partes[3].Trim().ToUpper();

            Console.WriteLine($"\nNome do animal: {nome} - Categoria Serviço contratado: {categoria} - Ano Criação: {anoCriacao} - Codigo: {codigo}");

    
            
        }while(entrada!=null);
    }
}