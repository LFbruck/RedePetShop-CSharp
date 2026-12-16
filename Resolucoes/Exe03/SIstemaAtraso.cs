
namespace RedePetShop.Resolucoes.Exe03;

public static class SistemaAtraso
{
    public static void Executar()
    {
        int diasAtraso = -1;
        int quantidadeAtrasos;
        int usuario = 1;
    

        double valorPorDiaAtrasado = 10.00;
        
        String situacao;

        do
        {
            Console.WriteLine("Informe os dias de atraso: (0 para finalizar) ");
            String entrada1 = Console.ReadLine();
            diasAtraso = int.Parse(entrada1);

            if(diasAtraso == 0)
            {
                break;
            }

            Console.WriteLine("Informe a quantidade de atrasos: ");
            String entrada2 = Console.ReadLine();
            quantidadeAtrasos = int.Parse(entrada2);

            double multa = diasAtraso * valorPorDiaAtrasado;
            if(quantidadeAtrasos >= 2)
            {
                multa = multa * 2;
            }

            if(quantidadeAtrasos == 0 || quantidadeAtrasos == 1)
            {
                situacao = "Regular";
            }else if(quantidadeAtrasos <= 5)
            {
                situacao = "Em Alerta";
            }else if(quantidadeAtrasos > 5)
            {
                situacao = "Suspenso";
            }
            else
            {
                situacao = "Erro: entrada invalida";
            }

            Console.WriteLine($"\n Usuario {usuario} - Dias de Atraso: {diasAtraso} - Quantidade Atraso: {quantidadeAtrasos} - Valor Multa R${multa} - Situacão: {situacao}");

            usuario+=1;
            
        }while(diasAtraso!= 0);


    }
}