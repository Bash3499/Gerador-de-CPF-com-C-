using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;

namespace Gerador_de_CPF
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Bem vindo ao meu gerador de CPF inicial");
            Random aleatorio = new Random();
            List<int> Numero = new List<int>();

            for (int i = 0; i < 9; i++)
            {
    
                Numero.Add(aleatorio.Next(0, 10));

            }

            int soma = 0;
            for(int i = 0; i < Numero.Count; i++)
            {
                soma += Numero[i] * (10 - i);
                
            }

            int conta = (soma * 10) % 11;
            if (conta == 10) conta = 0;

            Console.WriteLine("Seu primeiro digito é: " + conta);

            Numero.Add(conta);


            int validar = 0;

            for (int i = 0; i < Numero.Count; i++)
            {
                validar += Numero[i] * (11 - i);
            }

            int resultado = (validar * 10) % 11;
            if (resultado == 10) resultado = 0;

            Console.WriteLine("Seu segundo digito é: " + resultado);
            Numero.Add(resultado);
            Console.WriteLine("Seu CPF completo é: " + string.Join ("" , Numero));
        }
    }
}


