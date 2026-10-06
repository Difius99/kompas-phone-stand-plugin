namespace Wrapper
{
    using System;
    using System.Runtime.InteropServices;
    using Kompas6API5;
    using Kompas6Constants3D;

    public class KompasWrapper
    {
        private const string KompasProgId = "KOMPAS.Application.5";

        private const int MainLineStyle = 1;

        private KompasObject _kompas;

        private ksPart _part;

        private ksSketchDefinition _sketchDefinition;

        private ksDocument2D _sketchDocument;

        public void OpenKompas()
        {
            if (!IsKompasAlive())
            {
                try
                {
                    _kompas = (KompasObject)Marshal.GetActiveObject(KompasProgId);
                }
                catch (COMException)
                {
                    Type kompasType = Type.GetTypeFromProgID(KompasProgId);
                    if (kompasType == null)
                    {
                        throw new InvalidOperationException("КОМПАС-3D не установлен.");
                    }

                    _kompas = (KompasObject)Activator.CreateInstance(kompasType);
                }
            }

            _kompas.Visible = true;
            _kompas.ActivateControllerAPI();
        }

        public void CreateDocument()
        {
            ksDocument3D document = (ksDocument3D)_kompas.Document3D();
            document.Create(false, true);
            _part = (ksPart)document.GetPart((short)Part_Type.pTop_Part);
        }

        public ksEntity BeginSketch(Obj3dType plane)
        {
            ksEntity sketch = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_sketch);
            _sketchDefinition = (ksSketchDefinition)sketch.GetDefinition();
            _sketchDefinition.SetPlane(_part.GetDefaultEntity((short)plane));
            sketch.Create();
            _sketchDocument = (ksDocument2D)_sketchDefinition.BeginEdit();
            return sketch;
        }

        public void EndSketch()
        {
            _sketchDefinition.EndEdit();
            _sketchDefinition = null;
            _sketchDocument = null;
        }

        public void DrawLine(double x1, double y1, double x2, double y2)
        {
            _sketchDocument.ksLineSeg(x1, y1, x2, y2, MainLineStyle);
        }

        public void DrawArc(
            double centerX,
            double centerY,
            double radius,
            double startX,
            double startY,
            double endX,
            double endY)
        {
            const short counterClockwise = 1;
            _sketchDocument.ksArcByPoint(
                centerX,
                centerY,
                radius,
                startX,
                startY,
                endX,
                endY,
                counterClockwise,
                MainLineStyle);
        }

        public void ExtrudeSymmetric(ksEntity sketch, double depth)
        {
            ksEntity extrusion = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_bossExtrusion);
            ksBossExtrusionDefinition definition =
                (ksBossExtrusionDefinition)extrusion.GetDefinition();
            definition.directionType = (short)Direction_Type.dtMiddlePlane;
            definition.SetSideParam(true, (short)End_Type.etBlind, depth, 0, false);
            definition.SetSketch(sketch);
            extrusion.Create();
        }

        public void CutThroughAll(ksEntity sketch)
        {
            ksEntity cut = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_cutExtrusion);
            ksCutExtrusionDefinition definition = (ksCutExtrusionDefinition)cut.GetDefinition();
            definition.directionType = (short)Direction_Type.dtBoth;
            definition.SetSideParam(true, (short)End_Type.etThroughAll, 0, 0, false);
            definition.SetSideParam(false, (short)End_Type.etThroughAll, 0, 0, false);
            definition.SetSketch(sketch);
            cut.Create();
        }

        private bool IsKompasAlive()
        {
            if (_kompas == null)
            {
                return false;
            }

            try
            {
                _kompas.Visible = true;
                return true;
            }
            catch (Exception exception)
                when (exception is COMException || exception is InvalidComObjectException)
            {
                _kompas = null;
                return false;
            }
        }
    }
}
