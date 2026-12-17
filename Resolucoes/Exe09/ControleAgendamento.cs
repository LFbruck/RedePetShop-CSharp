using System.Data.Common;
using System.Runtime.InteropServices;

namespace   RedePetShop.Resolucoes.Exe09;
public class ControleAgendamento
{
    private readonly List<string> codigosUsados = [];
    public static bool ValidarCodigoUnico(string? entrada, out string codigoValidado)
    {
        codigoValidado = string.Empty;
        if (string.IsNullOrWhiteSpace(entrada))
        {
            return false;
        }

        string codigoLimpo = entrada.Trim();
        if(codigoLimpo.Length != 13 || !codigoLimpo.All(char.IsDigit))
        {
            return false;
        }

        codigoValidado = codigoLimpo;
        return true;
    }

    public void SolicitarAgendamento(string codigoEntrada)
    {
        if(!ValidarCodigoUnico(codigoEntrada,out string codigoValidado))
        {
            Console.WriteLine($"Atenção! Identificador invalido {codigoEntrada} - Informe um codigo valido com 13 digitos numericos!!");
            return;

        }

        try
        {
            if (codigosUsados.Contains(codigoValidado))
            {
                throw new AtendimentoJaAgendadoException(codigoValidado);
            }
            codigosUsados.Add(codigoValidado);
            Console.WriteLine($"Tudo ceto! Agendamento confirmado com codigo: {codigoValidado}");
          }catch(AtendimentoJaAgendadoException ex)
        {
            Console.WriteLine("Erro falha! {ex.message}");

        }
        finally
        {
            Console.WriteLine($"Processo Finalizado! ---> Codigo: {codigoValidado}");
        }
    }
    public static void Executar()
    {
        var controle = new ControleAgendamento();
        Console.WriteLine("Teste 1 - codigo: teste123(invalido):");
        controle.SolicitarAgendamento("teste123");
        Console.WriteLine("\nTeste 2 - codigo: 1234567890123 (valido):");
        controle.SolicitarAgendamento("1234567890123");
        Console.WriteLine("\nTeste 2 - codigo: 1234567890123 (ja sendo usado):");
        controle.SolicitarAgendamento("1234567890123");
    }
}