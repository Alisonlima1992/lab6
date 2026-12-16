using System;

namespace MathLib
{
    public class MathFunctions
    {
        public const double CentimetersPerInch = 2.54;

        public double InchesToCm(double inches)
        {
            if (double.IsNaN(inches) || double.IsInfinity(inches))
                throw new ArgumentException("Значение должно быть конечным числом");

            if (inches < 0)
                throw new ArgumentException("Длина в дюймах не может быть отрицательной");

            return inches * CentimetersPerInch;
        }

        public bool IsEven(double number)
        {
            if (double.IsNaN(number) || double.IsInfinity(number))
                throw new ArgumentException("Значение должно быть конечным числом");

            if (number != Math.Floor(number))
                throw new ArgumentException("Чётность определена только для целых чисел");

            return number % 2 == 0;
        }

        public int MaxValue(int[]? array)
        {
            if (array == null)
                throw new ArgumentException("Массив не задан");

            if (array.Length == 0)
                throw new ArgumentException("Массив пуст");

            int max = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > max)
                    max = array[i];
            }
            return max;
        }

        public int Mod(int a, int b)
        {
            if (b <= 0)
                throw new ArgumentException("Делитель должен быть положительным числом");

            int remainder = a % b;
            if (remainder < 0)
                remainder += b;
            return remainder;
        }
    }
}
