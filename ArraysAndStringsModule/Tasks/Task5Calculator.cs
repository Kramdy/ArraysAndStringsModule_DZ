using System;

namespace ArraysAndStringsModule.Tasks
{
//    Задание 5
//Пользователь с клавиатуры вводит в строку арифметическое выражение.Приложение должно посчитать
//его результат. Необходимо поддерживать только две
//операции: + и –.
    public static class Task5Calculator
    {
        public static void Run()
        {
            Console.WriteLine("\n=== Завдання 5: Обчислення виразу ===");
            Console.Write("Введіть вираз (наприклад 10+5-3): ");
            string input = Console.ReadLine() ?? "";

            int result = 0;
            int number = 0;
            char op = '+';

            foreach (char c in input + "+")
            {
                if (char.IsDigit(c))
                {
                    number = number * 10 + (c - '0');
                }
                else if (c == '+' || c == '-')
                {
                    result += (op == '+') ? number : -number;
                    op = c;
                    number = 0;
                }
            }

            Console.WriteLine($"Результат: {result}");
        }
    }
}
