using RedePetShop.Resolucoes.Exe07;
namespace RedePetShop.Resolucoes.Exe13;


public class ItemProcessado : EventArgs
{
    public Servico Item { get; }
    public DateTime HoraEvento { get; }
    public string Acao { get; }

    public ItemProcessado(Servico item, string acao, DateTime HoraEvento)
    {
        Item = item;
        Acao = acao;
        HoraEvento = HoraEvento;
    }
}