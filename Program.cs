namespace ConsoleApp14
{
    internal class Program
    {
        static void Main()
        {
            int n = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(factorial(n));
        }

        static int factorial(int n)
        {
            if (n == 1)
            {
                return 1;
            }
            else
            {
                return n *factorial(n-1);
            }
        }
    }
}
