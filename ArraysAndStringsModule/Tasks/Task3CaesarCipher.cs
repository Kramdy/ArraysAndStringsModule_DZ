using System;
using System.Linq;

namespace ArraysAndStringsModule.Tasks
{
//   Задание 3
//Пользователь вводит строку с клавиатуры.Необходимо зашифровать данную строку используя шифр Цезаря.
//Из Википедии:
//ДОМАШНЕЕ ЗАДАНИЕ
//1
//Шифр Цезаря — это вид шифра подстановки, в котором каждый символ в открытом тексте заменяется
//символом, находящимся на некотором постоянном числе
//позиций левее или правее него в алфавите.Например,
//в шифре со сдвигом вправо на 3, A была бы заменена на
//D, B станет E, и так далее
    public static class Task3CaesarCipher
    {
        public static void Run()
        {
            Console.WriteLine("\n=== Завдання 3: Шифр Цезаря ===");
            Console.Write("Введіть текст для шифрування: ");
            string input = Console.ReadLine() ?? "";

            Console.Write("Введіть зсув (наприклад, 3): ");
            if (!int.TryParse(Console.ReadLine(), out int shift))
            {
                Console.WriteLine("Некоректне число.");
                return;
            }

            string encrypted = Caesar(input, shift);
            string decrypted = Caesar(encrypted, -shift);

            Console.WriteLine($"Зашифровано: {encrypted}");
            Console.WriteLine($"Розшифровано: {decrypted}");
        }

        private static string Caesar(string input, int shift)
        {
            return new string(input.Select(c => ShiftChar(c, shift)).ToArray());
        }

        private static char ShiftChar(char c, int shift)
        {
            if (char.IsLetter(c))
            {
                char baseChar = char.IsUpper(c) ? 'A' : 'a';
                return (char)((((c - baseChar + shift) + 26) % 26) + baseChar);
            }
            return c;
        }
    }
}
