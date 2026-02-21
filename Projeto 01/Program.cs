using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_01 
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Nota1, Nota2, Pim, Media;

            Console.WriteLine("Nota1: ");
            Nota1 = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("Nota2: ");
            Nota2 = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("Pim: ");
            Pim = Convert.ToInt16(Console.ReadLine());

            Media = ((Nota1 * 40) + (Nota2 * 40) + (Pim * 20)) / 100;

            if (Media >= 7)
            {
                Console.WriteLine("Aluno Aprovado: ");
                
            }
            else
            {
                Console.WriteLine("Aluno Reprovado: ");
                
            }
        }
    }
}
