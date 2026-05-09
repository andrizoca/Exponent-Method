using System;

namespace Rhino
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Insert the base number: ");
            int baseNum = Convert.ToInt32(Console.ReadLine());

            Console.Write("Insert the index number: ");
            int powNum = Convert.ToInt32(Console.ReadLine());

            int result = GetPow(baseNum, powNum);

            Console.WriteLine($"{baseNum}^{powNum} = {result}");
        }

        static int GetPow(int baseNum, int powNum)
        {
            int result = 1;

            for (int i = 0; i < powNum; i++)
            {
                result *= baseNum;
            }

            return result;
        }
    }
}