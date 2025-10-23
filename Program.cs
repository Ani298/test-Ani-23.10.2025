using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Net.NetworkInformation;

namespace Test
{
    internal class Program
    {
        public static int factoriel(int a)
        {
            int factoriel = 1;
            for (int i=1;i<=a;i++)
            {
                factoriel *= i;
            }
            return factoriel;
        }
        public static bool nemci(int a)
        {
            string number = a.ToString();
            int length = number.Length;
            int sum= 0;
            for (int i=0;i<length;i++)
            {
                char current = number[i];
                int currenttt = current - 48;
                if (currenttt != '0')
                {
                    
                    int fact = factoriel(currenttt);
                    sum += fact;
                }
                else
                    continue;
                
            }
            if (sum == a)
            {
                return true;
            }
            else
                return false;
        }
        static void Main(string[] args)
        {
            int A = int.Parse(Console.ReadLine());
            int B = int.Parse(Console.ReadLine());
            for (int i=A;i<=B;i++)
            {
                if (nemci(i))
                {
                    Console.Write(i + " ");
                }
                else
                    continue;
            }
        }
    }
}
