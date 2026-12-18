using System.Xml.Serialization;
using RedePetShop.Resolucoes.Exe01;
using RedePetShop.Resolucoes.Exe02;
using RedePetShop.Resolucoes.Exe03;
using RedePetShop.Resolucoes.Exe04;
using RedePetShop.Resolucoes.Exe07;

public class Program
{
    public static void Main(string[] args)
    {

        Console.WriteLine("--------------------------------------------------------");
        Console.WriteLine("--------- Sistem de agendamentos - Rede de Pet Shops --------");
        Console.WriteLine($"Sistema operacional: {Environment.OSVersion}");
        Console.WriteLine($"Versão .Net: {Environment.Version}");
        Console.WriteLine("Dsenvolvido por: Luiz Filipe Bruck Reis Mattos");
        Console.WriteLine("\n--------------------------------------------------------");
        
        // Exe01();
        // Console.WriteLine("\n--------------------------------------------------------");
        // Exe02();
        // Console.WriteLine("\n--------------------------------------------------------");
        // Exe03();
        // Console.WriteLine("\n--------------------------------------------------------");
        // Exe04();
        // Console.WriteLine("\n--------------------------------------------------------");
        // Exe05();
        // Console.WriteLine("\n--------------------------------------------------------");
        // Exe06();
        // Console.WriteLine("\n--------------------------------------------------------");
        // Exe07();
        // Console.WriteLine("\n--------------------------------------------------------");
        // Exe08();
        // Console.WriteLine("\n--------------------------------------------------------");
        // Exe09();
        // Console.WriteLine("\n--------------------------------------------------------");
        // Exe10();
        // Console.WriteLine("\n--------------------------------------------------------");
        // Exe11();
        Console.WriteLine("\n--------------------------------------------------------");
        Exe12();
        Console.WriteLine("\n--------------------------------------------------------");
        Exe13();
    }

    public static void Exe01()
    {
        Console.WriteLine("EXERCICIO 1");
        Explicacao.Executar();
        
    }

    public static void Exe02()
    {
        Console.WriteLine("EXERCICIO 2");
        CalcularDiasDatas.Executar();
        
    }

    public static void Exe03()
    {
        Console.WriteLine("EXERCICIO 3");
        SistemaAtraso.Executar();
        
    }

    public static void Exe04()
    {
        Console.WriteLine("EXERCICIO 4");
        FormatacaoDeLinha.Executar();
    }

    public static void Exe05()
    {
        Console.WriteLine("EXERCICIO 5");
        FormatacaoDeLinhasRefatorado.Executar();
    }

    public static void Exe06()
    {
        Console.WriteLine("EXERCICIO 6");
        var servico6 = new RedePetShop.Resolucoes.Exe06.Servico("Banho","Estetica", 2026, "1234567890123");

        Console.WriteLine(servico6.ToString);

        servico6.AnoCriacao = 2028;
        Console.WriteLine($"Testando o nao maior que o ano atual: {servico6.AnoCriacao} (nao altera nao altera para o invalido)");
        servico6.CodigoServico = "284832";
        Console.WriteLine($"testando um codigo invalido: {servico6.CodigoServico} (nao altera para o invalido)");
    }

    public static void Exe07()
    {
        Console.WriteLine("EXERCICIO 7");
        ChecagemSubtipo.Executar();
    }

    public static void Exe08()
    {
        Console.WriteLine("EXERCICIO 8");
        RedePetShop.Resolucoes.Exe08.AgendaServicos.Executar();
    }

    public static void Exe09()
    {
        Console.WriteLine("EXERCICIO 9");
        RedePetShop.Resolucoes.Exe09.ControleAgendamento.Executar();
    }

    public static void Exe10()
    {
        Console.WriteLine("EXERCICIO 10");
        RedePetShop.Resolucoes.Ex10.MapaEspacoFisico.Executar();

    }

    public static void Exe11()
    {
        Console.WriteLine("EXERCICIO 11");
        RedePetShop.Resolucoes.Exe11.ExecucaoExe11.Executar();
    }

    public static void Exe12()
    {
        Console.WriteLine("EXERCICIO 12");
        RedePetShop.Resolucoes.Exe12.RevisaoHierarquia.Executar();
    }

    public static void Exe13()
    {
        Console.WriteLine("EXERCICIO 13");
        var sistema = new RedePetShop.Resolucoes.Exe13.SistemaIntegradoPetShop();
        
        sistema.Executar();
    }
}