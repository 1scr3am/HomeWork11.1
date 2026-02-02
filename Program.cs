static long Fibonacci(int n)
{
    if (n == 1)
        return 0;
    if (n == 2)
        return 1;

    return Fibonacci(n - 1) + Fibonacci(n - 2);
}

Console.Write("Enter the Fibonacci number: ");
int n = int.Parse(Console.ReadLine());


long result = Fibonacci(n);
Console.WriteLine($"The Fibonacci number under number {n}: {result}");