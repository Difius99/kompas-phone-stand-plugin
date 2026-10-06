namespace Wrapper
{
    using System;
    using Kompas6Constants3D;
    using Model;

    public class PhoneHolderBuilder
    {
        private const double CornerRadius = 10;

        private const double GrooveWidth = 10;

        private const double FrontWallThickness = 10;

        private const double GrooveOverlap = 1;

        private readonly KompasWrapper _wrapper;

        public PhoneHolderBuilder(KompasWrapper wrapper)
        {
            _wrapper = wrapper;
        }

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

        private void BuildGrooves(double length, double height, double angle, double depth)
        {
            var sketch = _wrapper.BeginSketch(Obj3dType.o3d_planeXOY);
            DrawGroove(length, height, angle, depth, 1);
            DrawGroove(length, height, angle, depth, -1);
            _wrapper.EndSketch();

            _wrapper.CutThroughAll(sketch);
        }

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
