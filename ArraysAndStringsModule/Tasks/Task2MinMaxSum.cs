using System;

namespace ArraysAndStringsModule.Tasks
{
//   Задание 2
//Дан двумерный массив размерностью 5×5, заполненный случайными числами из диапазона от –100 до 100.
//Определить сумму элементов массива, расположенных
//между минимальным и максимальным элементами.
    public static class Task2MinMaxSum
    {
        public static void Run()
        {
            Console.WriteLine("\n === Завдання 2: Сума між мін і макс ===");

            int[,] array = new int[5, 5];
            var rnd = new Random();
            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                    array[i, j] = rnd.Next(-100, 101);

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                    Console.Write($"{array[i, j],5}");
                Console.WriteLine();
            }

            int min = array[0, 0], max = array[0, 0];
            int minIndex = 0, maxIndex = 0;
            for (int i = 0; i < 25; i++)
            {
                int val = array[i / 5, i % 5];
                if (val < min) { min = val; minIndex = i; }
                if (val > max) { max = val; maxIndex = i; }
            }

            if (minIndex > maxIndex)
                (minIndex, maxIndex) = (maxIndex, minIndex);

            int sum = 0;
            for (int i = minIndex + 1; i < maxIndex; i++)
                sum += array[i / 5, i % 5];

            Console.WriteLine($"Сума між {min} і {max}: {sum}");
        }
    }
}
