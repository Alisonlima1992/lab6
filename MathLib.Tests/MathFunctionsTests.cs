using System;
using MathLib;
using NUnit.Framework;

namespace MathLib.Tests
{
    [TestFixture]
    public class InchesToCmTest
    {
        private MathFunctions math = null!;

        [SetUp]
        public void Init()
        {
            math = new MathFunctions();
        }

        [TestCase(1, 2.54)]
        [TestCase(10, 25.4)]
        [TestCase(0.5, 1.27)]
        [TestCase(0, 0)]
        public void InchesToCmTest_NormalCase(double inches, double expected)
        {
            Assert.AreEqual(expected, math.InchesToCm(inches), 1e-9);
        }

        [TestCase(-1)]
        [TestCase(-0.01)]
        public void InchesToCmTest_ThrowsOnNegative(double inches)
        {
            var exception = Assert.Throws<ArgumentException>(() => math.InchesToCm(inches));
            Assert.That(exception!.Message, Is.EqualTo("Длина в дюймах не может быть отрицательной"));
        }

        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        public void InchesToCmTest_ThrowsOnNotFinite(double inches)
        {
            var exception = Assert.Throws<ArgumentException>(() => math.InchesToCm(inches));
            Assert.That(exception!.Message, Is.EqualTo("Значение должно быть конечным числом"));
        }
    }

    [TestFixture]
    public class IsEvenTest
    {
        private MathFunctions math = null!;

        [SetUp]
        public void Init()
        {
            math = new MathFunctions();
        }

        [TestCase(4)]
        [TestCase(0)]
        [TestCase(-2)]
        [TestCase(1000000)]
        public void IsEvenTest_EvenNumbers(double n)
        {
            Assert.IsTrue(math.IsEven(n));
        }

        [TestCase(3)]
        [TestCase(-7)]
        [TestCase(1)]
        public void IsEvenTest_OddNumbers(double n)
        {
            Assert.IsFalse(math.IsEven(n));
        }

        [TestCase(2.5)]
        [TestCase(-0.1)]
        public void IsEvenTest_ThrowsOnFraction(double n)
        {
            var exception = Assert.Throws<ArgumentException>(() => math.IsEven(n));
            Assert.That(exception!.Message, Is.EqualTo("Чётность определена только для целых чисел"));
        }

        [Test]
        public void IsEvenTest_ThrowsOnNaN()
        {
            var exception = Assert.Throws<ArgumentException>(() => math.IsEven(double.NaN));
            Assert.That(exception!.Message, Is.EqualTo("Значение должно быть конечным числом"));
        }
    }

    [TestFixture]
    public class MaxValueTest
    {
        private MathFunctions math = null!;

        [SetUp]
        public void Init()
        {
            math = new MathFunctions();
        }

        [TestCase(new int[] { 1, 5, 3 }, 5)]
        [TestCase(new int[] { 9, 2, 3 }, 9)]
        [TestCase(new int[] { 1, 2, 30 }, 30)]
        [TestCase(new int[] { -5, -2, -9 }, -2)]
        [TestCase(new int[] { 7, 7, 7 }, 7)]
        [TestCase(new int[] { 42 }, 42)]
        [TestCase(new int[] { int.MinValue, int.MaxValue }, int.MaxValue)]
        public void MaxValueTest_NormalCase(int[] array, int expected)
        {
            Assert.AreEqual(expected, math.MaxValue(array));
        }

        [Test]
        public void MaxValueTest_ThrowsOnEmptyArray()
        {
            var exception = Assert.Throws<ArgumentException>(() => math.MaxValue(new int[0]));
            Assert.That(exception!.Message, Is.EqualTo("Массив пуст"));
        }

        [Test]
        public void MaxValueTest_ThrowsOnNull()
        {
            var exception = Assert.Throws<ArgumentException>(() => math.MaxValue(null));
            Assert.That(exception!.Message, Is.EqualTo("Массив не задан"));
        }
    }

    [TestFixture]
    public class ModTest
    {
        private MathFunctions math = null!;

        [SetUp]
        public void Init()
        {
            math = new MathFunctions();
        }

        [TestCase(10, 3, 1)]
        [TestCase(2, 5, 2)]
        [TestCase(7, 7, 0)]
        [TestCase(0, 4, 0)]
        [TestCase(12, 1, 0)]
        [TestCase(-7, 3, 2)]
        public void ModTest_NormalCase(int a, int b, int expected)
        {
            Assert.AreEqual(expected, math.Mod(a, b));
        }

        [Test]
        public void ModTest_ThrowsOnZeroDivisor()
        {
            var exception = Assert.Throws<ArgumentException>(() => math.Mod(10, 0));
            Assert.That(exception!.Message, Is.EqualTo("Делитель должен быть положительным числом"));
        }

        [TestCase(-3)]
        [TestCase(-1)]
        public void ModTest_ThrowsOnNegativeDivisor(int b)
        {
            var exception = Assert.Throws<ArgumentException>(() => math.Mod(10, b));
            Assert.That(exception!.Message, Is.EqualTo("Делитель должен быть положительным числом"));
        }

        [Test]
        public void ModTest_DoesNotThrowOnPositiveDivisor()
        {
            Assert.DoesNotThrow(() => math.Mod(10, 3));
        }
    }
}
