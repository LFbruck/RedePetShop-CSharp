
using RedePetShop.Resolucoes.Exe02;

namespace RedePetShop.Resolucoes.Exe06;

public class Servico
{
    private String nome;
    private String categoria;
    private int anoCriacao;
    private string codigoServico;

    public Servico(string nome, string categoria, int anoCriacao, string codigoServico)
    {
        Nome = nome;
        Categoria = categoria;
        AnoCriacao= anoCriacao;
        CodigoServico = codigoServico;
    }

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
    public string CodigoServico
    {
        get=> codigoServico;
        set {
            if(!string.IsNullOrWhiteSpace(value) && value.Length == 13 && value.All(char.IsDigit))
            {
                codigoServico = value;
            }
        }
    }

    public override string ToString()
    {
        return $"\nServiço: {Nome} -> categoria: {Categoria} -> Ano de Criação: {AnoCriacao} -> Codigo: {CodigoServico}";
    }

}