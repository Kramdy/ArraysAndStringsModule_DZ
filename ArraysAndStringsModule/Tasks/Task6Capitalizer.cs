using System;

namespace ArraysAndStringsModule.Tasks
{
//   Задание 6
//Пользователь с клавиатуры вводит некоторый текст.
//Приложение должно изменять регистр первой буквы
//каждого предложения на букву в верхнем регистре.
//ДОМАШНЕЕ ЗАДАНИЕ
//2
//Например, если пользователь ввёл: «today is a good
//day for walking.i will try to walk near the sea».
//Результат работы приложения: «Today is a good day
//for walking.I will try to walk near the sea».
    public static class Task6Capitalizer
    {
        public static void Run()
        {
            Console.WriteLine("\n=== Завдання 6: Велика літера в кожному реченні ===");
            Console.Write("Введіть текст: ");
            string text = Console.ReadLine() ?? "";

            string[] sentences = text.Split(new[] { ". " }, StringSplitOptions.None);

            for (int i = 0; i < sentences.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(sentences[i]))
                {
                    string s = sentences[i].TrimStart();
                    sentences[i] = char.ToUpper(s[0]) + s.Substring(1);
                }
            }

            string result = string.Join(". ", sentences);
            Console.WriteLine($"Результат: {result}");
        }
    }
}
