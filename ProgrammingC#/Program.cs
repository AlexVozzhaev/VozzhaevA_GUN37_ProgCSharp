using System;

namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 1. С помощью цикла for (или while) выведите первые 10 чисел Фиббоначи
            Console.WriteLine("Результат выполнения задания 1");
            int first = 0;
            int second = 1;

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(first);
                int next = first + second;
                first = second;
                second = next;
            }

            Console.WriteLine();

            // Задание 2. Используя цикл for, выведите все чётные числа от 2 до 20
            Console.WriteLine("Результат выполнения задания 2");
            for (int i = 2; i <= 20; i += 2)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine();

            // Задание 3. С помощью вложенных циклов for выведите таблицу умножения от 1 до 5. Каждая строка таблицы должна быть выведена в отдельной строке.
            Console.WriteLine("Результат выполнения задания 3");
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    Console.Write(i * j + "\t");
                }

                Console.WriteLine();
            }

            Console.WriteLine();

            // Задание 4. Дана строка string password = “qwerty”; Напишите программу для ввода пароля, которая считывает пользовательский ввод Console.ReadLine. Подсказка: используйте do-while
            Console.WriteLine("Результат выполнения задания 4");
            string password = "qwerty";
            string userInput;

            do
            {
                Console.Write("Введите пароль: ");
                userInput = Console.ReadLine() ?? "";

                if (userInput != password)
                {
                    Console.WriteLine("Пароль не верный");
                }

            }
            while (userInput != password);

            Console.WriteLine("Пароль верный");
        }
    }
}