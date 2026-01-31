using System.Globalization;

namespace Exercicio3
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Digite 4 números inteiros");
            int A = int.Parse(Console.ReadLine());
            int B = int.Parse(Console.ReadLine());
            int C = int.Parse(Console.ReadLine());
            int D = int.Parse(Console.ReadLine());

            int diferenca = (A * B) - (C * D);

            Console.WriteLine("Diferença é de " + diferenca);
        }
    }
}