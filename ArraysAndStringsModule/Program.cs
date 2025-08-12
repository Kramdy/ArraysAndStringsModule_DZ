using ArraysAndStringsModule.Tasks;

namespace ArraysAndStringsModule
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Task1Arrays.Run();
            Task2MinMaxSum.Run();
            Task3CaesarCipher.Run();
            Task4MatrixOps.Run();
            Task5Calculator.Run();
            Task6Capitalizer.Run();
            Task7WordFilter.Run();
        }
    }
}
