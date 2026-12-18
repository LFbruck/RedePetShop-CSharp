namespace RedePetShop.Resolucoes.Exe13;

public class Acoes
{
    private readonly string caminhoAcao;

    public int ContadorAcoesDoDia { get; private set; }

    public Acoes(string caminhoAcao)
    {
        this.caminhoAcao = caminhoAcao;
    }

    public void RegistrarAcaoNoArquivo(object sender, ItemProcessado e)
    {
        string linha = $"{e.Timestamp:yyyy-MM-dd HH:mm:ss} - {e.Acao} - {e.Item.CodigoServico} - {e.Item.Nome} /{e.Item.Categoria}";
        using StreamWriter writer = new(caminhoAcao, append: true);


        writer.WriteLine(linha);
    }

    public void IncrementarContadorDoDia(object? sender, ItemProcessado e)
    {
        ContadorAcoesDoDia+=1;
        Console.WriteLine($"(Contagem dia ) Total de ações registradas hoje: {ContadorAcoesDoDia}");
    }
}