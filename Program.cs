using static System.Runtime.InteropServices.JavaScript.JSType;

namespace eserciziArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N = 5;
            int[] num = { 5, 8, 9, 25, -5 };
            num = new int[N];
            for (int i = 0; i < N; i++)
            {
                Console.WriteLine("dammi un numero");
                num[i] = Convert.ToInt32(Console.ReadLine());
            }

            for (int z = num.Length - 1;z >= 0 ; z--)
            {
                Console.WriteLine(num[z]);
                
            }

        }
    }
}
