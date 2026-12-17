namespace RedePetShop.Resolucoes.Exe06;

public class Servico
{
    private String nome;
    private String categoria;
    private int anoCriacao;
    private string codigoServico;

    public string Nome
    {
        get => nome;
        set => nome = value;
    }
    public string Categoria
    {
        get => categoria;
        set => categoria = value;
    }

    public int AnoCriacao
    {
        get => anoCriacao;
        set
        {
            if(value <= DateTime.Now.Year)
            {
                anoCriacao =value;
            }
        }
    }
    public string CoidgoServico
    {
        get=> codigoServico;
        set => codigoServico = value;
    }


}