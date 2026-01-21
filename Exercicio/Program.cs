using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float numa = 254.758f;
            float numb = 1.25f;

            void Somar()
            {
                Console.WriteLine(numa + numb);
            }

            void Subtracao()
            {
                Console.WriteLine(numa - numb);
            }
            
            void Divisao()
            {
                Console.WriteLine(numa / numb);
            }
            
            void Multiplicacao()
            {
                Console.WriteLine(numa * numb);
            }

            Somar();
            Divisao();
            Subtracao();    
            Multiplicacao();

            List<string> bandas = new List<string>();
            int i = 0;
            do
            {
                Console.WriteLine("\nDigite sua banda favorita: ");
                string bandaFavorita = Console.ReadLine();
                bandas.Add(bandaFavorita);
                Console.WriteLine("Banda adicionada com sucesso!\n");

                Console.WriteLine("Digite 1 para sair, ou 0 para continuar\n");
                var entrada = Console.ReadLine();

                if (int.TryParse(entrada, out int opcao))
                {
                    Console.WriteLine($"\nOpção valida: {opcao}");
                }
                else
                {
                    Console.WriteLine("\nEntrada invalida, digite apenas números");
                }

            } while (i == 1);

            for (i = 0; i < bandas.Count; i++)
            {
                Console.WriteLine($"Banda: {bandas[i]}");
            }

            List<int> somando = new List<int> {25 + 1050 + 152262 + 68456123 + 51351};
            foreach (int sum in somando)
            {
                Console.WriteLine($"A soma de todos os itens é: {sum}");
            }

        }

    }
}
