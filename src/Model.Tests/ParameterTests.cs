namespace Model.Tests
{
    using System;
    using NUnit.Framework;

    //TODO: В модульных тестах не надо ставить XML комментарии, т.к. его части отдельно не вызываются, комментарии ставятся только к общим вызываемым частям (константам, например). Для самих тестов достаточно TestName.
    /// <summary>
    /// Проверяет создание числового параметра и изменение его значения на
    /// границах диапазона и за их пределами.
    /// </summary>
    [TestFixture]
    public class ParameterTests
    {
        /// <summary>
        /// Проверяет, что конструктор сохраняет границы и начальное
        /// значение.
        /// </summary>
        [Test(Description = "Позитивный тест конструктора")]
        public void Constructor_CorrectArguments_SetsProperties()
        {
            var parameter = new Parameter(10, 30, 20);

            Assert.Multiple(() =>
            {
                Assert.That(parameter.MinValue, Is.EqualTo(10));
                Assert.That(parameter.MaxValue, Is.EqualTo(30));
                Assert.That(parameter.Value, Is.EqualTo(20));
            });
        }

        /// <summary>
        /// Проверяет отказ конструктора при минимуме больше максимума.
        /// </summary>
        [Test(Description =
            "Негативный тест конструктора: минимум больше максимума")]
        public void Constructor_MinGreaterThanMax_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => new Parameter(30, 10, 20));
        }

        /// <summary>
        /// Проверяет отказ конструктора при начальном значении вне
        /// диапазона.
        /// </summary>
        [Test(Description =
            "Негативный тест конструктора: значение вне диапазона")]
        public void Constructor_ValueOutOfRange_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => new Parameter(10, 30, 40));
        }

        /// <summary>
        /// Проверяет присваивание значения внутри диапазона и на его
        /// границах.
        /// </summary>
        /// <param name="value">Задаваемое значение.</param>
        [TestCase(10, TestName = "Value_SetMinValue_ValueIsSet")]
        [TestCase(25.5, TestName = "Value_SetValueInsideRange_ValueIsSet")]
        [TestCase(30, TestName = "Value_SetMaxValue_ValueIsSet")]
        public void Value_SetCorrectValue_ValueIsSet(double value)
        {
            var parameter = new Parameter(10, 30, 20);

            parameter.Value = value;

            Assert.That(parameter.Value, Is.EqualTo(value));
        }

        /// <summary>
        /// Проверяет исключение и сохранение прежнего значения при
        /// недопустимом вводе.
        /// </summary>
        /// <param name="value">Задаваемое значение.</param>
        [TestCase(
            9.99,
            TestName = "Value_SetValueLessThanMin_ThrowsArgumentException")]
        [TestCase(
            30.01,
            TestName = "Value_SetValueGreaterThanMax_ThrowsArgumentException")]
        [TestCase(
            double.NaN,
            TestName = "Value_SetNaN_ThrowsArgumentException")]
        [TestCase(
            double.PositiveInfinity,
            TestName = "Value_SetInfinity_ThrowsArgumentException")]
        public void Value_SetIncorrectValue_ThrowsArgumentException(
            double value)
        {
            var parameter = new Parameter(10, 30, 20);

            Assert.Throws<ArgumentException>(
                () => parameter.Value = value);
            Assert.That(parameter.Value, Is.EqualTo(20));
        }
    }
}
