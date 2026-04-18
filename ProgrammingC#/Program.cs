class Program
{
    static void Main(string[] args)
    {
        //    Console.WriteLine("Enter first integer:");
        //    if (!int.TryParse(Console.ReadLine(), out var a))
        //    {
        //        Console.WriteLine("Not a number!");
        //        return;
        //    }

        //    Console.WriteLine("Enter second integer:");
        //    if (!int.TryParse(Console.ReadLine(), out var b))
        //    {
        //        Console.WriteLine("Not a number!");
        //        return;
        //    }

        //    Console.WriteLine("Enter operator (&, |, ^):");
        //    string? op = Console.ReadLine();

        //    if (string.IsNullOrWhiteSpace(op) || op.Length != 1)
        //    {
        //        Console.WriteLine("Error");
        //        return;
        //    }

        //    int result;

        //    switch (op)
        //    {
        //        case "&":
        //            result = a & b;
        //            break;

        //        case "|":
        //            result = a | b;
        //            break;

        //        case "^":
        //            result = a ^ b;
        //            break;

        //        default:
        //            Console.WriteLine("Error: operator must be &, |, or ^.");
        //            return;
        //    }

        //    Console.WriteLine($"Decimal: {result}");
        //    Console.WriteLine($"Binary: {Convert.ToString(result, 2)}");
        //    Console.WriteLine($"Hexadecimal: {result:X}");
        //}
   
        {
            int[] fibonacciArray = { 0, 1, 1, 2, 3, 5, 8, 13 };

            string[] monthsArray =
            {
                "January", "February", "March", "April",
                "May", "June", "July", "August",
                "September", "October", "November", "December"
            };

            int[,] matrixArray =
            {
                { 2, 3, 4 },
                { 4, 9, 16 },
                { 8, 27, 64 }
            };

            double[][] jaggedArray =
            {
                new double[] { 1, 2, 3, 4, 5 },
                new double[] { Math.E, Math.PI },
                new double[] { Math.Log10(1), Math.Log10(10), Math.Log10(100), Math.Log10(1000) }
            };

            int[] array = { 1, 2, 3, 4, 5 };
            int[] array2 = { 7, 8, 9, 10, 11, 12, 13 };

            var result = CopyArrays(array, array2, 3);
            Console.WriteLine("Результат копирования по заданию 5");
            Console.WriteLine(string.Join(", ", result));

            ResizeArray(ref array, array.Length * 2);
            Console.WriteLine("Изменение размера массива по заданию 6:");
            Console.WriteLine(string.Join(", ", array));
        }

        static int[] CopyArrays(int[] source, int[] destination, int length)
        {
            Array.Copy(source, destination, length);
            return destination;
        }

        static void ResizeArray(ref int[] array, int newSize)
        {
            Array.Resize(ref array, newSize);
        }
    }
}