namespace Model.Tests
{
    using NUnit.Framework;

    //TODO: В модульных тестах не надо ставить XML комментарии, т.к. его части отдельно не вызываются, комментарии ставятся только к общим вызываемым частям (константам, например). Для самих тестов достаточно TestName.
    /// <summary>
    /// Проверяет совместимость размеров канавок и скругления.
    /// </summary>
    [TestFixture]
    public class AdditionalParametersTests
    {
        /// <summary>
        /// Проверяет предельные значения и пересечение профилей.
        /// </summary>
        /// <param name="length">Длина основания.</param>
        /// <param name="angle">Угол канавки.</param>
        /// <param name="depth">Глубина.</param>
        /// <param name="width">Ширина канавки.</param>
        /// <param name="limit">Ожидаемый максимум.</param>
        /// <param name="valid">Ожидаемый результат проверки.</param>
        [TestCase(80, 30, 10, 14, 14, true)]
        [TestCase(80, 30, 10, 14.01, 14, false)]
        [TestCase(80, 30, 14, 10.53, 10.53, true)]
        [TestCase(80, 30, 14, 10.54, 10.53, false)]
        [TestCase(80, 30, 14, 16, 10.53, false)]
        [TestCase(80, 75, 14, 16, 16, true)]
        [TestCase(150, 60, 6, 6, 16, true)]
        [TestCase(150, 60, 6, 5.99, 16, false)]
        [TestCase(150, 60, 6, 16.01, 16, false)]
        public void GrooveWidth_ChecksWeb(
            double length,
            double angle,
            double depth,
            double width,
            double limit,
            bool valid)
        {
            var model = new PhoneHolderParameters();
            model.SetValue(ParameterType.Length, length);
            model.SetValue(ParameterType.Angle, angle);
            model.SetValue(ParameterType.GrooveDepth, depth);
            model.SetValue(ParameterType.GrooveWidth, width);
            Assert.That(model.MaxGrooveWidth, Is.EqualTo(limit));
            Assert.That(model.IsValid, Is.EqualTo(valid));
        }

        /// <summary>
        /// Увеличение длины устраняет ошибку без повторного ввода ширины.
        /// </summary>
        [Test]
        public void GrooveWidth_LengthChanged_Revalidates()
        {
            var model = new PhoneHolderParameters();
            model.SetValue(ParameterType.Length, 80);
            model.SetValue(ParameterType.Angle, 30);
            model.SetValue(ParameterType.GrooveWidth, 16);
            Assert.That(model.GetError(ParameterType.GrooveWidth), Does.Contain("увеличьте L"));
            model.SetValue(ParameterType.Length, 88);
            Assert.That(model.IsValid, Is.True);
        }

        /// <summary>
        /// Проверяет радиус при разных высотах основания.
        /// </summary>
        /// <param name="height">Высота основания.</param>
        /// <param name="radius">Заданный радиус.</param>
        /// <param name="valid">Ожидаемый результат проверки.</param>
        [TestCase(10, 1, true)]
        [TestCase(10, 2.5, true)]
        [TestCase(10, 2.51, false)]
        [TestCase(20, 0.99, false)]
        [TestCase(20, 5, true)]
        [TestCase(30, 7.5, true)]
        [TestCase(30, 7.51, false)]
        public void FilletRadius_LimitedByHeight(double height, double radius, bool valid)
        {
            var model = new PhoneHolderParameters { FilletEnabled = true };
            model.SetValue(ParameterType.Height, height);
            model.SetValue(ParameterType.GrooveDepth, height / 2);
            model.SetValue(ParameterType.FilletRadius, radius);
            Assert.That(model.MaxFilletRadius, Is.EqualTo(height / 4));
            Assert.That(model.IsValid, Is.EqualTo(valid));
        }

        /// <summary>
        /// Ошибка скрытого радиуса учитывается только при включении.
        /// </summary>
        [Test]
        public void FilletRadius_Disabled_IgnoresInvalidInput()
        {
            var model = new PhoneHolderParameters();
            model.SetValue(ParameterType.FilletRadius, double.NaN);
            Assert.That(model.IsValid, Is.True);
            model.FilletEnabled = true;
            Assert.That(model.IsValid, Is.False);
            model.SetValue(ParameterType.FilletRadius, 6);
            Assert.That(model.IsValid, Is.False);
            model.SetValue(ParameterType.Height, 24);
            Assert.That(model.IsValid, Is.True);
        }
    }
}
