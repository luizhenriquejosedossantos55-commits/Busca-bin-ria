
using System;

namespace BubbleSort.Models
{
    public class Ordenar
    {
        public int[] numeros = new int[5];

        public int EncontrarNumero { get; set; }

        public void AdicionarNumeros()
        {
            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write($"Digite o {i + 1}º número: ");
                numeros[i] = int.Parse(Console.ReadLine()!);
            }
        }

        public void Mensagem()
        {
            Console.WriteLine("Números digitados:");

            foreach (int numero in numeros)
            {
                Console.WriteLine(numero);
            }
        }

        public void OrdenarNumeros()
        {
            for (int i = 0; i < numeros.Length - 1; i++)
            {
                for (int j = 0; j < numeros.Length - i - 1; j++)
                {
                    if (numeros[j] > numeros[j + 1])
                    {
                        int temp = numeros[j];
                        numeros[j] = numeros[j + 1];
                        numeros[j + 1] = temp;
                    }
                }
            }

            Console.WriteLine("Números ordenados:");

            foreach (int numero in numeros)
            {
                Console.WriteLine(numero);
            }
        }

         public int InformarNumero(int EncontrarNumero)
        {
            Console.WriteLine("Números digitados:");

            Console.WriteLine($"O número informado é: {EncontrarNumero}");
            return EncontrarNumero;
        }


        public void buscarNumero(int EncontrarNumero)
        {
            int indiceEncontrado = -1;

            for (int i = 0; i < numeros.Length; i++)
            {
                if (numeros[i] == EncontrarNumero)
                {
                    indiceEncontrado = i;
                    break;
                }
            }

            if (indiceEncontrado != -1)
            {
                Console.WriteLine($"O número {EncontrarNumero} foi encontrado no índice {indiceEncontrado}.");
            }
            else
            {
                Console.WriteLine($"O número {EncontrarNumero} não foi encontrado na lista.");
            }
        }
    }
}




