namespace RedePetShop.Resolucoes.Exe01;

public static class Explicacao
{
    public static void Executar()
{
    Console.WriteLine("EXERCICIO 1");
        String resposta = "O .net sdk ele tem todas as ferramentas necessárias para compilar, criar e desenvolver o projeto em C#, a BCL (base class library) é onde esta as classes fundamentais do c#, o sdk transforma o codigo em uma linguagem chamada IL, igual o java faz com bytecode, ja o CLR ele é responsavel por gerenciar o garbege collector e compilar esse IL usando o just in time e executando o codigo na maquina. Esse processo faz com que esse codigo funciona em qualquer maquina que tenha o CLR instalado para executar o IL.";
        Console.WriteLine($"Resposta: {resposta}");
}
}