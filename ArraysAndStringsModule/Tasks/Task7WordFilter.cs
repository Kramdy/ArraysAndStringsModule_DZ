using System;
using System.Text.RegularExpressions;

namespace ArraysAndStringsModule.Tasks
{
//  Задание 7
//Создайте приложение, проверяющее текст на недопустимые слова.Если недопустимое слово найдено, оно
//должно быть заменено на набор символов*. По итогам
//работы приложения необходимо показать статистику
//действий.
    public static class Task7WordFilter
    {
        public static void Run()
        {
            Console.WriteLine("\n=== Завдання 7: Фільтр слів ===");
            Console.Write("Введіть текст: ");
            string text = Console.ReadLine() ?? "";

            Console.Write("Недопустиме слово: ");
            string banned = Console.ReadLine() ?? "";

            int count = 0;
            string pattern = $@"\b{Regex.Escape(banned)}\b";

            string result = Regex.Replace(text, pattern, m =>
            {
                count++;
                return new string('*', m.Length);
            }, RegexOptions.IgnoreCase);

            Console.WriteLine("\nОчищений текст:");
            Console.WriteLine(result);
            Console.WriteLine($"Знайдено і замінено {count} раз(ів) слово \"{banned}\".");
        }
    }
}
