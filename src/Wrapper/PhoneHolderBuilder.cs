namespace Wrapper
{
    using System;
    using System.Diagnostics;
    using Kompas6Constants3D;
    using Model;

    /// <summary>
    /// Строит в КОМПАС-3D основание подставки и вырезает в нём пазы по
    /// заданным размерам.
    /// </summary>
    public class PhoneHolderBuilder
    {
        /// <summary>
        /// Выход профиля канавки за поверхность основания для сквозного
        /// выреза, мм.
        /// </summary>
        private const double GrooveOverlap = 1;

        /// <summary>
        /// Средства управления документом и геометрическими операциями
        /// КОМПАС-3D.
        /// </summary>
        private readonly KompasWrapper _wrapper = new KompasWrapper();

        /// <summary>
        /// Создаёт в КОМПАС-3D деталь держателя с основанием и двумя
        /// канавками.
        /// </summary>
        /// <param name="parameters">
        /// Размеры и угол наклона канавки держателя.
        /// </param>
        public void Build(PhoneHolderParameters parameters)
        {
            if (parameters == null || !parameters.IsValid)
            {
                //TODO: RSDN
                throw new ArgumentException("Проверьте параметры держателя.", nameof(parameters));
            }

            double length = parameters.GetValue(ParameterType.Length);
            double width = parameters.GetValue(ParameterType.Width);
            double height = parameters.GetValue(ParameterType.Height);
            double angle = parameters.GetValue(ParameterType.Angle);
            double depth = parameters.GetValue(ParameterType.GrooveDepth);

            _wrapper.OpenKompas();
            _wrapper.CreateDocument();
            BuildBase(length, width, height);
            if (parameters.FilletEnabled)
            {
                //TODO: RSDN
                _wrapper.FilletBase(height, parameters.GetValue(ParameterType.FilletRadius));
            }

            BuildGrooves(length, height, angle, depth, parameters.GetValue(ParameterType.GrooveWidth));
        }

        /// <summary>
        /// Строит и закрывает только что созданную тестовую деталь.
        /// </summary>
        /// <param name="parameters">Размеры тестовой детали.</param>
        /// <returns>Время построения без закрытия документа.</returns>
        public TimeSpan BuildTestModel(PhoneHolderParameters parameters)
        {
            var timer = Stopwatch.StartNew();
            Build(parameters);
            timer.Stop();
            _wrapper.CloseTestDocument();
            return timer.Elapsed;
        }

        /// <summary>
        /// Строит основание выдавливанием контура со скруглёнными углами.
        /// </summary>
        /// <param name="length">Длина основания, мм.</param>
        /// <param name="width">Ширина основания, мм.</param>
        /// <param name="height">Высота основания, мм.</param>
        private void BuildBase(double length, double width, double height)
        {
            double halfLength = length / 2;
            double halfWidth = width / 2;
            double radius = PhoneHolderParameters.CornerRadius;
            double right = halfLength - radius;
            double top = halfWidth - radius;

            var sketch = _wrapper.BeginSketch(Obj3dType.o3d_planeXOZ);
            _wrapper.DrawLine(-right, -halfWidth, right, -halfWidth);
            _wrapper.DrawArc(
                right, -top, radius, right, -halfWidth, halfLength, -top);
            _wrapper.DrawLine(halfLength, -top, halfLength, top);
            _wrapper.DrawArc(
                right, top, radius, halfLength, top, right, halfWidth);
            _wrapper.DrawLine(right, halfWidth, -right, halfWidth);
            _wrapper.DrawArc(
                -right, top, radius, -right, halfWidth, -halfLength, top);
            _wrapper.DrawLine(-halfLength, top, -halfLength, -top);
            _wrapper.DrawArc(
                -right, -top, radius, -halfLength, -top, -right, -halfWidth);
            _wrapper.EndSketch();

            _wrapper.ExtrudeSymmetric(sketch, height);
        }

        /// <summary>
        /// Вырезает две наклонные канавки по общему эскизу.
        /// </summary>
        /// <param name="length">Длина основания, мм.</param>
        /// <param name="height">Высота основания, мм.</param>
        /// <param name="angle">Угол наклона канавки, градусы.</param>
        /// <param name="depth">Глубина канавки, мм.</param>
        /// <param name="grooveWidth">Ширина канавок по нормали, мм.</param>
        private void BuildGrooves(
            double length,
            double height,
            double angle,
            double depth,
            double grooveWidth)
        {
            var sketch = _wrapper.BeginSketch(Obj3dType.o3d_planeXOY);
            DrawGroove(length, height, angle, depth, grooveWidth, 1);
            DrawGroove(length, height, angle, depth, grooveWidth, -1);
            _wrapper.EndSketch();

            _wrapper.CutThroughAll(sketch);
        }

        /// <summary>
        /// Строит замкнутый профиль одной канавки на выбранной стороне
        /// основания.
        /// </summary>
        /// <param name="length">Длина основания, мм.</param>
        /// <param name="height">Высота основания, мм.</param>
        /// <param name="angle">Угол наклона канавки, градусы.</param>
        /// <param name="depth">Глубина канавки, мм.</param>
        /// <param name="grooveWidth">Ширина канавки по нормали, мм.</param>
        /// <param name="side">
        /// Сторона профиля: 1 для верхней канавки, −1 для нижней.
        /// </param>
        private void DrawGroove(
            double length,
            double height,
            double angle,
            double depth,
            double grooveWidth,
            int side)
        {
            double radians = angle * Math.PI / 180;
            double halfOpening =
                grooveWidth / Math.Sin(radians) / 2;

            double bottomY = (height / 2) - depth;
            double bottomCenterX =
                (length / 2) - PhoneHolderParameters.FrontWallThickness - halfOpening;

            double topY = (height / 2) + GrooveOverlap;
            double topCenterX =
                bottomCenterX - ((topY - bottomY) / Math.Tan(radians));

            double[] xs =
            {
                bottomCenterX - halfOpening,
                bottomCenterX + halfOpening,
                topCenterX + halfOpening,
                topCenterX - halfOpening,
            };
            double[] ys = { bottomY, bottomY, topY, topY };

            for (int i = 0; i < xs.Length; i++)
            {
                int next = (i + 1) % xs.Length;
                _wrapper.DrawLine(
                    side * xs[i],
                    side * ys[i],
                    side * xs[next],
                    side * ys[next]);
            }
        }
    }
}
