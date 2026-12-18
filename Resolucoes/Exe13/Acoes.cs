namespace RedePetShop.Resolucoes.Exe13;

public class Acoes
{
    private readonly string caminhoAcao;

    public int ContadorAcoesDoDia { get; private set; }

    public Acoes(string caminhoAcao)
    {
        caminhoAcao = caminhoAcao;
    }

    public void RegistrarLogEmArquivo(object sender, ItemProcessado e)
    {
        string linha = $"{e.TimeStamp:yyyy-MM-dd HH:mm:ss} - {e.Acao} - {e.Item.CodigoServico} - {e.Item.Nome} /{e.Item.Categoria}";
        using StreamWriter writer = new(caminhoAcao, append: true);


        writer.WriteLine(linha);
    }

    public void IncrementarContadorDoDia(object? sender, ItemProcessado e)
    {
        ContadorAcoesDoDia+=1;
        Console.WriteLine($"[Contador do dia] Total de ações registradas hoje: {ContadorAcoesDoDia}");
    }
}