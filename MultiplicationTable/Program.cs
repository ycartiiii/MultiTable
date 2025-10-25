
namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int N = int.Parse(Console.ReadLine());
            int[] products = new int[10];
            int sum = 0;
            int evenCount = 0;
            int oddCount = 0;
            Console.WriteLine($"Multiplication Table of {N}");
            for (int i = 1; i <= 10; i++)
            {
                products[i - 1] = N * i;
                Console.WriteLine($"{N} x {i} = {products[i - 1]}");
                sum += products[i - 1];
                if (products[i - 1] % 2 == 0)
                    evenCount++;
                else
                    oddCount++;
            }
            Console.WriteLine($"\nSum of all products: {sum}");
            Console.WriteLine($"Even Numbers: {evenCount}");
            Console.WriteLine($"Odd Numbers: {oddCount}");
            Console.WriteLine($"The sum of all products is {(sum % 2 == 0 ? "EVEN" : "ODD")}.");
        }
    }
}
