using System;
namespace MatheApp
{
    class MathExercise
    {
        public static void Main(String[] args)
        {
            double num = 832.342;
            int num2 = -423;
            double num3 = 43;
            Console.WriteLine(Math.Sqrt(num)); // Zieht die Quadratwurzel aus der Variabel num
                                                // Calculates the square root of the number

            Console.WriteLine(Math.Round(num));
            Console.WriteLine(Math.Abs(num));
            Console.WriteLine(Math.Max(num2, num3));
            Console.WriteLine(Math.Min(num,num3));
        }
    }
}