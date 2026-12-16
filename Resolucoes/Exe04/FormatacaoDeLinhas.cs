namespace RedePetShop.Resolucoes.Exe04;
    
public static class FormatacaoDeLinha
{
    public static void Executar()
    {   
        String entrada = "";
        do
        {
            Console.WriteLine("Digite os dados que deseja inserir ");
            Console.WriteLine("exemplo: (Nome do animal;Categoria do Serviço;Ano de Nascimento;Codigo(AA000)) ");
            Console.WriteLine("Pressione ENTER para encerrar a operação.");
            entrada = Console.ReadLine();
            

            String[] partes = entrada.Split(";");
            if(partes.Length < 4)
            {
                Console.WriteLine("Erro: o linha deve conter 4 campos.");
                continue;
            }

            String nome = partes[0].Trim();
            String servico = partes[1].Trim();
            String anoNascimento = partes[2].Trim();
            String codigo = partes[3].Trim();

            Console.WriteLine($"Nome do animal: {nome} - Serviço contratado: {servico} - Ano nascimento: {anoNascimento} - Codigo: {codigo}");

    
            
        }while(entrada!=null);
    }
}