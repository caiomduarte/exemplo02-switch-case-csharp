using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplo_Cores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1 Passo - Declarar as variaveis
            string cor;

            //2 Passo - Entrada
            Console.Write("Digite uma cor em inglês: ");
            cor = Console.ReadLine();
           

            switch (cor)
            {
                case "GREEN":
                    Console.Write("A cor digitada em PT-BR é VERDE!");
                break;

                case "BLUE":
                    Console.Write("A cor digitada em PT-BR é AZUL!");
                break;

                case "RED":
                    Console.Write("A cor digitada em PT-B é VERMELHO");
                 break;

                case "YELLOW":
                    Console.Write("A cor digitada em PT-BR é AMARELO");
                break;
    
                default:
                    Console.Write("Cor não identificada");
                break;  



            }

        }
    }
}
