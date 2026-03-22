class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter first integer:");
        if (!int.TryParse(Console.ReadLine(), out var a))
        {
            Console.WriteLine("Not a number!");
            return;
        }

        Console.WriteLine("Enter second integer:");
        if (!int.TryParse(Console.ReadLine(), out var b))
        {
            Console.WriteLine("Not a number!");
            return;
        }

        Console.WriteLine("Enter operator (&, |, ^):");
        string? op = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(op) || op.Length != 1)
        {
            Console.WriteLine("Error");
            return;
        }

        int result;

        switch (op)
        {
            case "&":
                result = a & b;
                break;

            case "|":
                result = a | b;
                break;

            case "^":
                result = a ^ b;
                break;

            default:
                Console.WriteLine("Error: operator must be &, |, or ^.");
                return;
        }

        Console.WriteLine($"Decimal: {result}");
        Console.WriteLine($"Binary: {Convert.ToString(result, 2)}");
        Console.WriteLine($"Hexadecimal: {result:X}");
    }
}