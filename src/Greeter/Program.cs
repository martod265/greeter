using Greeter;

Console.WriteLine(Greeting.For(args.Length > 0 ? args[0] : "world"));

static long Factorial(int n)
{
    long result = 1;
    for (int i = 2; i <= n; i++)
    {
        result *= i;
    }
    return result;
}

Console.WriteLine($"5! = {Factorial(5)}");