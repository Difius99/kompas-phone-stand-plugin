namespace Model.Tests
{
    using System;
    using NUnit.Framework;

    /// <summary>
    /// Модульные тесты класса <see cref="PhoneHolderParameters"/>.
    /// </summary>
    [TestFixture]
    public class PhoneHolderParametersTests
    {
        /// <summary>
        /// Проверяемый экземпляр параметров.
        /// </summary>
        private PhoneHolderParameters _parameters;

        /// <summary>
        /// Создает параметры со значениями по умолчанию перед каждым тестом.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _parameters = new PhoneHolderParameters();
        }

        /// <summary>
        /// Проверяет значения и ограничения параметров по умолчанию.
        /// </summary>
        /// <param name="type">Тип параметра.</param>
        /// <param name="min">Ожидаемый минимум.</param>
        /// <param name="max">Ожидаемый максимум.</param>
        /// <param name="value">Ожидаемое значение по умолчанию.</param>
        [TestCase(ParameterType.Length, 80, 200, 150)]
        [TestCase(ParameterType.Width, 60, 120, 80)]
        [TestCase(ParameterType.Height, 10, 30, 20)]
        [TestCase(ParameterType.Angle, 30, 75, 60)]
        [TestCase(ParameterType.GrooveDepth, 5, 15, 10)]
        public void Constructor_Default_ParametersMatchTechnicalTask(
            ParameterType type,
            double min,
            double max,
            double value)
        {
            Parameter parameter = _parameters.GetParameter(type);

            Assert.Multiple(() =>
            {
                Assert.That(parameter.MinValue, Is.EqualTo(min));
                Assert.That(parameter.MaxValue, Is.EqualTo(max));
                Assert.That(_parameters.GetValue(type), Is.EqualTo(value));
            });
        }

        /// <summary>
        /// Проверяет, что значения по умолчанию допускают построение.
        /// </summary>
        [Test(Description = "Параметры по умолчанию корректны")]
        public void IsValid_DefaultParameters_ReturnsTrue()
        {
            Assert.Multiple(() =>
            {
                Assert.That(_parameters.IsValid, Is.True);
                Assert.That(_parameters.GrooveDepthError, Is.Empty);
            });
        }

        /// <summary>
        /// Проверяет запись допустимого значения.
        /// </summary>
        [Test(Description = "Позитивный тест SetValue")]
        public void SetValue_CorrectValue_ValueIsSet()
        {
            _parameters.SetValue(ParameterType.Length, 120);

            Assert.That(_parameters.GetValue(ParameterType.Length), Is.EqualTo(120));
        }

        /// <summary>
        /// Проверяет, что значение вне диапазона отклоняется и не записывается.
        /// </summary>
        [Test(Description = "Негативный тест SetValue")]
        public void SetValue_ValueOutOfRange_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => _parameters.SetValue(ParameterType.Width, 200));
            Assert.That(_parameters.GetValue(ParameterType.Width), Is.EqualTo(80));
        }

        /// <summary>
        /// Проверяет пересчет допустимого диапазона глубины канавки от высоты.
        /// </summary>
        /// <param name="height">Высота держателя.</param>
        /// <param name="expectedMin">Ожидаемая минимальная глубина.</param>
        /// <param name="expectedMax">Ожидаемая максимальная глубина.</param>
        [TestCase(10, 5, 7, TestName = "GrooveDepthRange_MinHeight_LimitedByOwnMin")]
        [TestCase(20, 6, 14, TestName = "GrooveDepthRange_MiddleHeight_DependsOnHeight")]
        [TestCase(30, 9, 15, TestName = "GrooveDepthRange_MaxHeight_LimitedByOwnMax")]
        public void GrooveDepthRange_HeightChanged_RangeIsRecalculated(
            double height,
            double expectedMin,
            double expectedMax)
        {
            _parameters.SetValue(ParameterType.Height, height);

            Assert.Multiple(() =>
            {
                Assert.That(_parameters.MinGrooveDepth, Is.EqualTo(expectedMin).Within(1e-9));
                Assert.That(_parameters.MaxGrooveDepth, Is.EqualTo(expectedMax).Within(1e-9));
            });
        }

        /// <summary>
        /// Проверяет граничные значения зависимости 0,3·H ≤ d ≤ 0,7·H.
        /// </summary>
        /// <param name="height">Высота держателя.</param>
        /// <param name="depth">Глубина канавки.</param>
        [TestCase(20, 6, TestName = "IsValid_DepthEqualsMinRatio_ReturnsTrue")]
        [TestCase(20, 14, TestName = "IsValid_DepthEqualsMaxRatio_ReturnsTrue")]
        public void IsValid_DepthOnDependencyBound_ReturnsTrue(double height, double depth)
        {
            _parameters.SetValue(ParameterType.Height, height);
            _parameters.SetValue(ParameterType.GrooveDepth, depth);

            Assert.That(_parameters.IsValid, Is.True);
        }

        /// <summary>
        /// Проверяет сообщение, если канавка слишком мелкая для высоты.
        /// </summary>
        [Test(Description = "Глубина меньше 0,3·H")]
        public void GrooveDepthError_DepthLessThanMin_SuggestsIncreaseDepth()
        {
            _parameters.SetValue(ParameterType.Height, 30);
            _parameters.SetValue(ParameterType.GrooveDepth, 8);

            Assert.Multiple(() =>
            {
                Assert.That(_parameters.IsValid, Is.False);
                Assert.That(_parameters.GrooveDepthError, Does.Contain("увеличьте d"));
            });
        }

        /// <summary>
        /// Проверяет сообщение, если канавка слишком глубокая для высоты.
        /// </summary>
        [Test(Description = "Глубина больше 0,7·H")]
        public void GrooveDepthError_DepthGreaterThanMax_SuggestsDecreaseDepth()
        {
            _parameters.SetValue(ParameterType.Height, 10);
            _parameters.SetValue(ParameterType.GrooveDepth, 10);

            Assert.Multiple(() =>
            {
                Assert.That(_parameters.IsValid, Is.False);
                Assert.That(_parameters.GrooveDepthError, Does.Contain("уменьшите d"));
            });
        }
    }
}
