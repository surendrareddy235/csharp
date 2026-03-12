using System.Transactions;

class me
{
    public static void Main(string[] args)
    {
        Console.WriteLine("give the first number: ");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine($"this is the first number:{n}");
        Console.WriteLine("give the second number: ");
        int n1 = int.Parse(Console.ReadLine());
        Console.WriteLine($"this is the second number:{n1}");
        Console.WriteLine("enter the operator:");
        var op = Console.ReadLine();
        if (op == "+")
        {
            Console.WriteLine($"the result is: {n + n1}");
        }
        if (op == "-")
        {
            Console.WriteLine($"the result is: {n - n1}");
        }
        if (op == "*")
        {
            Console.WriteLine($"the result is: {n * n1}");
        }
        if (op == "/")
        {
            Console.WriteLine($"the result is: {n / n1}");
        }
    }
}