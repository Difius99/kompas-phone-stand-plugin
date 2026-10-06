namespace Wrapper
{
    using System;
    using Kompas6Constants3D;
    using Model;

    /// <summary>
    /// Построитель трехмерной модели держателя телефона.
    /// </summary>
    public class PhoneHolderBuilder
    {
        /// <summary>
        /// Радиус скругления углов основания, мм.
        /// </summary>
        private const double CornerRadius = 10;

        /// <summary>
        /// Ширина канавки под телефон (по нормали к ее стенкам), мм.
        /// </summary>
        private const double GrooveWidth = 10;

        /// <summary>
        /// Толщина стенки между канавкой и передним краем основания, мм.
        /// </summary>
        private const double FrontWallThickness = 10;

        /// <summary>
        /// Выход контура канавки за верхнюю грань для чистого выреза, мм.
        /// </summary>
        private const double GrooveOverlap = 1;

        /// <summary>
        /// Обертка API КОМПАС-3D.
        /// </summary>
        private readonly KompasWrapper _wrapper;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="PhoneHolderBuilder"/>.
        /// </summary>
        /// <param name="wrapper">Обертка API КОМПАС-3D.</param>
        public PhoneHolderBuilder(KompasWrapper wrapper)
        {
            _wrapper = wrapper;
        }

        /// <summary>
        /// Строит модель держателя телефона в новом документе КОМПАС-3D.
        /// </summary>
        /// <param name="parameters">Параметры держателя.</param>
        public void Build(PhoneHolderParameters parameters)
        {
            double length = parameters.GetValue(ParameterType.Length);
            double width = parameters.GetValue(ParameterType.Width);
            double height = parameters.GetValue(ParameterType.Height);
            double angle = parameters.GetValue(ParameterType.Angle);
            double depth = parameters.GetValue(ParameterType.GrooveDepth);

            _wrapper.OpenKompas();
            _wrapper.CreateDocument();
            BuildBase(length, width, height);
            BuildGrooves(length, height, angle, depth);
        }

        /// <summary>
        /// Строит основание: прямоугольник со скругленными углами,
        /// выдавленный на высоту держателя.
        /// </summary>
        /// <param name="length">Длина основания L.</param>
        /// <param name="width">Ширина основания W.</param>
        /// <param name="height">Высота держателя H.</param>
        private void BuildBase(double length, double width, double height)
        {
            double halfLength = length / 2;
            double halfWidth = width / 2;
            double right = halfLength - CornerRadius;
            double top = halfWidth - CornerRadius;

            var sketch = _wrapper.BeginSketch(Obj3dType.o3d_planeXOZ);
            _wrapper.DrawLine(-right, -halfWidth, right, -halfWidth);
            _wrapper.DrawArc(right, -top, CornerRadius, right, -halfWidth, halfLength, -top);
            _wrapper.DrawLine(halfLength, -top, halfLength, top);
            _wrapper.DrawArc(right, top, CornerRadius, halfLength, top, right, halfWidth);
            _wrapper.DrawLine(right, halfWidth, -right, halfWidth);
            _wrapper.DrawArc(-right, top, CornerRadius, -right, halfWidth, -halfLength, top);
            _wrapper.DrawLine(-halfLength, top, -halfLength, -top);
            _wrapper.DrawArc(-right, -top, CornerRadius, -halfLength, -top, -right, -halfWidth);
            _wrapper.EndSketch();

            _wrapper.ExtrudeSymmetric(sketch, height);
        }

        /// <summary>
        /// Вырезает две наклонные канавки под телефон поперек основания:
        /// верхнюю у переднего края и симметричную ей относительно центра
        /// детали нижнюю у заднего края.
        /// </summary>
        /// <param name="length">Длина основания L.</param>
        /// <param name="height">Высота держателя H.</param>
        /// <param name="angle">Угол наклона α, градусы.</param>
        /// <param name="depth">Глубина канавки d.</param>
        private void BuildGrooves(double length, double height, double angle, double depth)
        {
            var sketch = _wrapper.BeginSketch(Obj3dType.o3d_planeXOY);
            DrawGroove(length, height, angle, depth, 1);
            DrawGroove(length, height, angle, depth, -1);
            _wrapper.EndSketch();

            _wrapper.CutThroughAll(sketch);
        }

        /// <summary>
        /// Рисует контур канавки в текущем эскизе.
        /// </summary>
        /// <param name="length">Длина основания L.</param>
        /// <param name="height">Высота держателя H.</param>
        /// <param name="angle">Угол наклона α, градусы.</param>
        /// <param name="depth">Глубина канавки d.</param>
        /// <param name="side">
        /// 1 — канавка в верхней грани, -1 — канавка в нижней грани,
        /// симметричная верхней относительно центра детали.
        /// </param>
        private void DrawGroove(
            double length,
            double height,
            double angle,
            double depth,
            int side)
        {
            double radians = angle * Math.PI / 180;
            double halfOpening = GrooveWidth / Math.Sin(radians) / 2;

            double bottomY = (height / 2) - depth;
            double bottomCenterX = (length / 2) - FrontWallThickness - halfOpening;

            double topY = (height / 2) + GrooveOverlap;
            double topCenterX = bottomCenterX - ((topY - bottomY) / Math.Tan(radians));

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
