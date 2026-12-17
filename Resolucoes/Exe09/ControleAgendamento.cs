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
    }
}