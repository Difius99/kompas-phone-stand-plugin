namespace Model.Tests
{
    using System;
    using NUnit.Framework;

    //TODO: В модульных тестах не надо ставить XML комментарии, т.к. его части отдельно не вызываются, комментарии ставятся только к общим вызываемым частям (константам, например). Для самих тестов достаточно TestName.
    /// <summary>
    /// Проверяет начальные размеры подставки, допустимые диапазоны и
    /// сообщения об ошибках.
    /// </summary>
    [TestFixture]
    public class PhoneHolderParametersTests
    {
        /// <summary>
        /// Сверяет границы и начальное значение параметра с техническим
        /// заданием.
        /// </summary>
        /// <param name="type">Тип параметра держателя.</param>
        /// <param name="min">Ожидаемая нижняя граница.</param>
        /// <param name="max">Ожидаемая верхняя граница.</param>
        /// <param name="value">Ожидаемое начальное значение.</param>
        [TestCase(ParameterType.Length, 80, 200, 150)]
        [TestCase(ParameterType.Width, 60, 120, 80)]
        [TestCase(ParameterType.Height, 10, 30, 20)]
        [TestCase(ParameterType.Angle, 30, 75, 60)]
        [TestCase(ParameterType.GrooveDepth, 5, 15, 10)]
        [TestCase(ParameterType.GrooveWidth, 6, 16, 10)]
        [TestCase(ParameterType.FilletRadius, 1, 7.5, 2)]
        public void Constructor_Default_ParametersMatchTechnicalTask(
            ParameterType type,
            double min,
            double max,
            double value)
        {
            var parameters = new PhoneHolderParameters();

            Parameter parameter = parameters.GetParameter(type);

            Assert.Multiple(() =>
            {
                Assert.That(parameter.MinValue, Is.EqualTo(min));
                Assert.That(parameter.MaxValue, Is.EqualTo(max));
                Assert.That(parameters.GetValue(type), Is.EqualTo(value));
            });
        }

        /// <summary>
        /// Проверяет допустимость начального набора размеров.
        /// </summary>
        [Test(Description = "Параметры по умолчанию корректны")]
        public void IsValid_DefaultParameters_ReturnsTrue()
        {
            var parameters = new PhoneHolderParameters();

            Assert.Multiple(() =>
            {
                Assert.That(parameters.IsValid, Is.True);
                Assert.That(
                    parameters.GetError(
                        ParameterType.GrooveDepth), Is.Empty);
            });
        }

        /// <summary>
        /// Проверяет сохранение допустимой длины основания.
        /// </summary>
        [Test(Description = "Позитивный тест SetValue")]
        public void SetValue_CorrectValue_ValueIsSet()
        {
            var parameters = new PhoneHolderParameters();

            parameters.SetValue(ParameterType.Length, 120);

            Assert.That(
                parameters.GetValue(
                    ParameterType.Length), Is.EqualTo(120));
        }

        /// <summary>
        /// Проверяет регистрацию ошибки и сохранение прежней ширины при
        /// выходе за границы.
        /// </summary>
        [Test(Description =
            "Негативный тест SetValue: значение вне диапазона")]
        public void SetValue_ValueOutOfRange_ErrorIsStored()
        {
            var parameters = new PhoneHolderParameters();

            parameters.SetValue(ParameterType.Width, 200);

            Assert.Multiple(() =>
            {
                Assert.That(
                    parameters.GetValue(
                        ParameterType.Width), Is.EqualTo(80));
                Assert.That(
                    parameters.GetError(
                        ParameterType.Width), Is.Not.Empty);
                Assert.That(parameters.IsValid, Is.False);
            });
        }

        /// <summary>
        /// Проверяет сообщение о нечисловом вводе и сохранение прежнего
        /// угла.
        /// </summary>
        [Test(Description = "Негативный тест SetValue: введено не число")]
        public void SetValue_NaN_ErrorAsksForNumber()
        {
            var parameters = new PhoneHolderParameters();

            parameters.SetValue(ParameterType.Angle, double.NaN);

            Assert.Multiple(() =>
            {
                Assert.That(
                    parameters.GetValue(
                        ParameterType.Angle), Is.EqualTo(60));
                Assert.That(
                    parameters.GetError(ParameterType.Angle),
                    Is.EqualTo("Введите число."));
            });
        }

        /// <summary>
        /// Проверяет снятие ошибки после исправления длины основания.
        /// </summary>
        [Test(Description = "Исправление значения снимает ошибку")]
        public void SetValue_CorrectValueAfterError_ErrorIsCleared()
        {
            var parameters = new PhoneHolderParameters();

            parameters.SetValue(ParameterType.Length, 500);
            parameters.SetValue(ParameterType.Length, 100);

            Assert.Multiple(() =>
            {
                Assert.That(
                    parameters.GetError(ParameterType.Length), Is.Empty);
                Assert.That(parameters.IsValid, Is.True);
            });
        }

        /// <summary>
        /// Проверяет, что ошибки нескольких параметров сохраняются
        /// раздельно.
        /// </summary>
        [Test(Description =
            "Ошибки хранятся по каждому параметру отдельно")]
        public void SetValue_SeveralIncorrectValues_EachParameterHasError()
        {
            var parameters = new PhoneHolderParameters();

            parameters.FilletEnabled = true;
            parameters.SetValue(ParameterType.GrooveWidth, 0);
            parameters.SetValue(ParameterType.FilletRadius, 0);
            parameters.SetValue(ParameterType.Length, 0);
            parameters.SetValue(ParameterType.Width, 0);
            parameters.SetValue(ParameterType.Height, 0);
            parameters.SetValue(ParameterType.Angle, 0);
            parameters.SetValue(ParameterType.GrooveDepth, 0);

            foreach (
                ParameterType type in Enum.GetValues(
                    typeof(ParameterType)))
            {
                Assert.That(
                    parameters.GetError(type),
                    Is.Not.Empty,
                    type.ToString());
            }
        }

        /// <summary>
        /// Проверяет пересчёт обеих границ глубины при изменении высоты
        /// основания.
        /// </summary>
        /// <param name="height">Высота основания, мм.</param>
        /// <param name="expectedMin">
        /// Ожидаемая минимальная глубина, мм.
        /// </param>
        /// <param name="expectedMax">
        /// Ожидаемая максимальная глубина, мм.
        /// </param>
        [TestCase(
            10,
            5,
            7,
            TestName = "GrooveDepthRange_MinHeight_LimitedByOwnMin")]
        [TestCase(
            20,
            6,
            14,
            TestName = "GrooveDepthRange_MiddleHeight_DependsOnHeight")]
        [TestCase(
            30,
            9,
            15,
            TestName = "GrooveDepthRange_MaxHeight_LimitedByOwnMax")]
        public void GrooveDepthRange_HeightChanged_RangeIsRecalculated(
            double height,
            double expectedMin,
            double expectedMax)
        {
            var parameters = new PhoneHolderParameters();

            parameters.SetValue(ParameterType.Height, height);

            Assert.Multiple(() =>
            {
                Assert.That(
                    parameters.MinGrooveDepth, Is.EqualTo(
                        expectedMin).Within(1e-9));
                Assert.That(
                    parameters.MaxGrooveDepth, Is.EqualTo(
                        expectedMax).Within(1e-9));
            });
        }

        /// <summary>
        /// Проверяет допустимость глубины на границах диапазона для
        /// заданной высоты.
        /// </summary>
        /// <param name="height">Высота основания, мм.</param>
        /// <param name="depth">Глубина канавки, мм.</param>
        [TestCase(
            20,
            6,
            TestName = "IsValid_DepthEqualsMinRatio_ReturnsTrue")]
        [TestCase(
            20,
            14,
            TestName = "IsValid_DepthEqualsMaxRatio_ReturnsTrue")]
        public void IsValid_DepthOnDependencyBound_ReturnsTrue(
            double height, double depth)
        {
            var parameters = new PhoneHolderParameters();

            parameters.SetValue(ParameterType.Height, height);
            parameters.SetValue(ParameterType.GrooveDepth, depth);

            Assert.That(parameters.IsValid, Is.True);
        }

        /// <summary>
        /// Проверяет подсказку при глубине канавки ниже допустимого
        /// минимума.
        /// </summary>
        [Test(Description = "Глубина меньше 0,3·H")]
        public void GetError_DepthLessThanMin_SuggestsIncreaseDepth()
        {
            var parameters = new PhoneHolderParameters();

            parameters.SetValue(ParameterType.Height, 30);
            parameters.SetValue(ParameterType.GrooveDepth, 8);

            Assert.Multiple(() =>
            {
                Assert.That(parameters.IsValid, Is.False);
                Assert.That(
                    parameters.GetError(ParameterType.GrooveDepth),
                    Does.Contain("увеличьте d"));
            });
        }

        /// <summary>
        /// Проверяет подсказку при глубине канавки выше допустимого
        /// максимума.
        /// </summary>
        [Test(Description = "Глубина больше 0,7·H")]
        public void GetError_DepthGreaterThanMax_SuggestsDecreaseDepth()
        {
            var parameters = new PhoneHolderParameters();

            parameters.SetValue(ParameterType.Height, 10);
            parameters.SetValue(ParameterType.GrooveDepth, 10);

            Assert.Multiple(() =>
            {
                Assert.That(parameters.IsValid, Is.False);
                Assert.That(
                    parameters.GetError(ParameterType.GrooveDepth),
                    Does.Contain("уменьшите d"));
            });
        }
    }
}
