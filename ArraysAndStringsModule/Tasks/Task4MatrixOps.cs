using System;

namespace ArraysAndStringsModule.Tasks
{
//    Задание 4
//Создайте приложение, которое производит операции
//над матрицами:
//■ Умножение матрицы на число;
//■ Сложение матриц;
//■ Произведение матриц.
    public static class Task4MatrixOps
    {
        public static void Run()
        {
            Console.WriteLine("\n=== Завдання 4: Операції над матрицями ===");

            int[,] matrix1 = { { 1, 2 }, { 3, 4 } };
            int[,] matrix2 = { { 5, 6 }, { 7, 8 } };
            int scalar = 2;

            Console.WriteLine("Матриця 1:");
            PrintMatrix(matrix1);

            Console.WriteLine("Матриця 2:");
            PrintMatrix(matrix2);

            Console.WriteLine("Множення матриці 1 на число 2:");
            PrintMatrix(MultiplyByScalar(matrix1, scalar));

            Console.WriteLine("Сума матриць:");
            PrintMatrix(Add(matrix1, matrix2));

            Console.WriteLine("Добуток матриць:");
            PrintMatrix(Multiply(matrix1, matrix2));
        }

        private static int[,] MultiplyByScalar(int[,] m, int scalar)
        {
            int rows = m.GetLength(0), cols = m.GetLength(1);
            int[,] result = new int[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = m[i, j] * scalar;
            return result;
        }

        private static int[,] Add(int[,] m1, int[,] m2)
        {
            int rows = m1.GetLength(0), cols = m1.GetLength(1);
            int[,] result = new int[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = m1[i, j] + m2[i, j];
            return result;
        }

        private static int[,] Multiply(int[,] m1, int[,] m2)
        {
            int[,] result = new int[2, 2];
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    for (int k = 0; k < 2; k++)
                        result[i, j] += m1[i, k] * m2[k, j];
            return result;
        }

        private static void PrintMatrix(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                    Console.Write($"{matrix[i, j],4}");
                Console.WriteLine();
            }
        }
    }
}
