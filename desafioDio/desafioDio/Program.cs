using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace desafioDio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nome;
            double experiencia = 0;
                        
            Console.WriteLine("Bem vindo ao programa jogo");

            Console.WriteLine("Por favor, digite o nome");
            nome = Console.ReadLine();

            Console.WriteLine("Por favor, digite a experiência");
            experiencia = int.Parse(Console.ReadLine());

            if (experiencia <= 1000)
            {
                Console.WriteLine($"O herói de nome {nome} está no nível de FERRO");                
            }

            else if (experiencia >= 1001 && experiencia <= 2000)
            {
                Console.WriteLine($"O herói de nome {nome} está no nível de BRONZE");
            }

            else if (experiencia >= 2001 && experiencia <= 5000)
            {
                Console.WriteLine($"O herói de nome {nome} está no nível de PRATA");
            }

            else if (experiencia >= 5001 && experiencia <= 7000)
            {
                Console.WriteLine($"O herói de nome {nome} está no nível de OURO");
            }

            else if (experiencia >= 7001 && experiencia <= 8000)
            {
                Console.WriteLine($"O herói de nome {nome} está no nível de PLATINA");
            }

            else if (experiencia >= 8001 && experiencia <= 9000)
            {
                Console.WriteLine($"O herói de nome {nome} está no nível de ASCENDENTE");
            }

            else if (experiencia >= 9001 && experiencia <= 10000)
            {
                Console.WriteLine($"O herói de nome {nome} está no nível de IMORTAL");
            }

            else if (experiencia >= 10001)
            {
                Console.WriteLine($"O herói de nome {nome} está no nível de RADIANTE");
            }
            

            Console.WriteLine("Aperte enter para sair");
            Console.ReadLine();

          
        }
    }
}
