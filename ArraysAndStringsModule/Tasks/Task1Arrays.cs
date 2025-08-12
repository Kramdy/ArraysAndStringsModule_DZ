using System;

namespace ArraysAndStringsModule.Tasks
{
//   Задание 1
//Объявить одномерный(5 элементов) массив с именем A и двумерный массив(3 строки, 4 столбца) дробных чисел с именем B.Заполнить одномерный массив
//А числами, введенными с клавиатуры пользователем, а
//двумерный массив В случайными числами с помощью
//циклов.Вывести на экран значения массивов: массива
//А в одну строку, массива В — в виде матрицы.Найти в
//данных массивах общий максимальный элемент, минимальный элемент, общую сумму всех элементов, общее
//произведение всех элементов, сумму четных элементов
//массива А, сумму нечетных столбцов массива В.
    public static class Task1Arrays
    {
        public static void Run()
        {
            Console.WriteLine("\n === Завдання 1: Масиви ===");

            int[] A = new int[5];
            Console.WriteLine("\n Введіть 5 чисел для масиву A:");
            for (int i = 0; i < A.Length; i++)
            {
                Console.Write($"A[{i}]: ");
                A[i] = int.Parse(Console.ReadLine()!);
            }

            double[,] B = new double[3, 4];
            var rnd = new Random();
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 4; j++)
                    B[i, j] = Math.Round(rnd.NextDouble() * 100, 2);

            Console.WriteLine("A: " + string.Join(" ", A));
            Console.WriteLine("B (матриця):");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                    Console.Write($"{B[i, j],6}");
                Console.WriteLine();
            }

            double max = A[0], min = A[0], sum = 0, product = 1;
            foreach (var a in A)
            {
                if (a > max) max = a;
                if (a < min) min = a;
                sum += a;
                product *= a;
            }

            foreach (var b in B)
            {
                if (b > max) max = b;
                if (b < min) min = b;
                sum += b;
                product *= b;
            }

            int evenSumA = 0;
            foreach (var a in A)
                if (a % 2 == 0) evenSumA += a;

            double oddColSum = 0;
            for (int j = 0; j < 4; j += 2)
                for (int i = 0; i < 3; i++)
                    oddColSum += B[i, j];

            Console.WriteLine($"Максимум: {max}, Мінімум: {min}");
            Console.WriteLine($"Сума: {sum}, Добуток: {product:F2}");
            Console.WriteLine($"Сума парних в A: {evenSumA}");
            Console.WriteLine($"Сума непарних стовпців у B: {oddColSum:F2}");
        }
    }
}
