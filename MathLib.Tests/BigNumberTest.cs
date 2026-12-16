using System;
using EnemyEditor;
using NUnit.Framework;

namespace MathLib.Tests
{
    [TestFixture]
    public class BigNumberTest
    {
        [TestCase("3712117", "15512900", "19225017")]
        [TestCase("1000000000", "999999999", "1999999999")]
        [TestCase("999", "1", "1000")]
        [TestCase("999999999", "1", "1000000000")]
        [TestCase("0", "0", "0")]
        [TestCase("123", "0", "123")]
        public void AddTest(string a, string b, string expected)
        {
            var n1 = new BigNumber(a);
            var n2 = new BigNumber(b);
            var result = n1 + n2;
            Assert.AreEqual(expected, result.ToString());
        }

        [TestCase("3712117", "1911900", "1800217")]
        [TestCase("1000000", "1", "999999")]
        [TestCase("1000", "1", "999")]
        [TestCase("12345", "12345", "0")]
        [TestCase("500", "0", "500")]
        public void SubTest(string a, string b, string expected)
        {
            var n1 = new BigNumber(a);
            var n2 = new BigNumber(b);
            var result = n1 - n2;
            Assert.AreEqual(expected, result.ToString());
        }

        [TestCase("1", "2")]
        [TestCase("999999", "1000000")]
        public void SubTest_ThrowsOnNegativeResult(string a, string b)
        {
            var n1 = new BigNumber(a);
            var n2 = new BigNumber(b);
            var exception = Assert.Throws<InvalidOperationException>(() => { var _ = n1 - n2; });
            Assert.That(exception!.Message, Is.EqualTo("Результат вычитания отрицателен."));
        }

        [TestCase("7135654", "23", "164120042")]
        [TestCase("123456789", "987654321", "121932631112635269")]
        [TestCase("999", "999", "998001")]
        [TestCase("123456", "0", "0")]
        [TestCase("1", "1000000", "1000000")]
        public void MulTest(string a, string b, string expected)
        {
            var n1 = new BigNumber(a);
            var n2 = new BigNumber(b);
            var result = n1 * n2;
            Assert.AreEqual(expected, result.ToString());
        }

        [TestCase("10014217", "3", "3338072")]
        [TestCase("10", "3", "3")]
        [TestCase("999999", "1000", "999")]
        [TestCase("121932631112635269", "987654321", "123456789")]
        [TestCase("5", "7", "0")]
        [TestCase("0", "5", "0")]
        public void DivTest(string a, string b, string expected)
        {
            var n1 = new BigNumber(a);
            var n2 = new BigNumber(b);
            var result = n1 / n2;
            Assert.AreEqual(expected, result.ToString());
        }

        [Test]
        public void DivTest_ThrowsOnZero()
        {
            var n1 = new BigNumber("10");
            var n2 = new BigNumber("0");
            var exception = Assert.Throws<DivideByZeroException>(() => { var _ = n1 / n2; });
            Assert.That(exception!.Message, Is.EqualTo("Деление на ноль."));
        }

        [TestCase("19005017", "19005017")]
        [TestCase("000123", "123")]
        [TestCase("0", "0")]
        [TestCase("1000000", "1000000")]
        public void ToStringTest(string input, string expected)
        {
            Assert.AreEqual(expected, new BigNumber(input).ToString());
        }

        [TestCase("12a3")]
        [TestCase("-5")]
        [TestCase("")]
        public void ConstructorTest_ThrowsOnInvalidString(string input)
        {
            Assert.Throws<ArgumentException>(() => new BigNumber(input));
        }

        [Test]
        public void EqualsTest_SameNumberDifferentObjects()
        {
            var n1 = new BigNumber("1000000000");
            var n2 = new BigNumber("1000000000");
            Assert.IsFalse(ReferenceEquals(n1, n2));
            Assert.IsTrue(n1.Equals(n2));
            Assert.IsTrue(n1 == n2);
        }

        [TestCase("5", "7", true)]
        [TestCase("1000", "999", false)]
        [TestCase("42", "42", false)]
        public void LessThanTest(string a, string b, bool expected)
        {
            Assert.AreEqual(expected, new BigNumber(a) < new BigNumber(b));
        }

        [Test]
        public void ImmutabilityTest_OperationDoesNotChangeOperands()
        {
            var n1 = new BigNumber("100");
            var n2 = new BigNumber("23");
            var _ = n1 + n2;
            Assert.AreEqual("100", n1.ToString());
            Assert.AreEqual("23", n2.ToString());
        }
    }
}
