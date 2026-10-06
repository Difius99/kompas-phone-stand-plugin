namespace Wrapper
{
    using System;
    using System.Runtime.InteropServices;
    using Kompas6API5;
    using Kompas6Constants3D;

    /// <summary>
    /// Обертка над API САПР КОМПАС-3D.
    /// </summary>
    public class KompasWrapper
    {
        /// <summary>
        /// Программный идентификатор КОМПАС-3D.
        /// </summary>
        private const string KompasProgId = "KOMPAS.Application.5";

        /// <summary>
        /// Стиль линии «Основная».
        /// </summary>
        private const int MainLineStyle = 1;

        /// <summary>
        /// Объект приложения КОМПАС-3D.
        /// </summary>
        private KompasObject _kompas;

        /// <summary>
        /// Деталь активного трехмерного документа.
        /// </summary>
        private ksPart _part;

        /// <summary>
        /// Определение редактируемого эскиза.
        /// </summary>
        private ksSketchDefinition _sketchDefinition;

        /// <summary>
        /// Двумерный документ редактируемого эскиза.
        /// </summary>
        private ksDocument2D _sketchDocument;

        /// <summary>
        /// Подключается к запущенному КОМПАС-3D или запускает новый экземпляр.
        /// </summary>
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

        /// <summary>
        /// Создает новый документ «Деталь».
        /// </summary>
        public void CreateDocument()
        {
            ksDocument3D document = (ksDocument3D)_kompas.Document3D();
            document.Create(false, true);
            _part = (ksPart)document.GetPart((short)Part_Type.pTop_Part);
        }

        /// <summary>
        /// Создает эскиз на базовой плоскости и открывает его для редактирования.
        /// </summary>
        /// <param name="plane">Базовая плоскость эскиза.</param>
        /// <returns>Созданный эскиз.</returns>
        public ksEntity BeginSketch(Obj3dType plane)
        {
            ksEntity sketch = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_sketch);
            _sketchDefinition = (ksSketchDefinition)sketch.GetDefinition();
            _sketchDefinition.SetPlane(_part.GetDefaultEntity((short)plane));
            sketch.Create();
            _sketchDocument = (ksDocument2D)_sketchDefinition.BeginEdit();
            return sketch;
        }

        /// <summary>
        /// Завершает редактирование текущего эскиза.
        /// </summary>
        public void EndSketch()
        {
            _sketchDefinition.EndEdit();
            _sketchDefinition = null;
            _sketchDocument = null;
        }

        /// <summary>
        /// Рисует отрезок в текущем эскизе.
        /// </summary>
        /// <param name="x1">Абсцисса начальной точки.</param>
        /// <param name="y1">Ордината начальной точки.</param>
        /// <param name="x2">Абсцисса конечной точки.</param>
        /// <param name="y2">Ордината конечной точки.</param>
        public void DrawLine(double x1, double y1, double x2, double y2)
        {
            _sketchDocument.ksLineSeg(x1, y1, x2, y2, MainLineStyle);
        }

        /// <summary>
        /// Рисует дугу против часовой стрелки в текущем эскизе.
        /// </summary>
        /// <param name="centerX">Абсцисса центра.</param>
        /// <param name="centerY">Ордината центра.</param>
        /// <param name="radius">Радиус дуги.</param>
        /// <param name="startX">Абсцисса начальной точки.</param>
        /// <param name="startY">Ордината начальной точки.</param>
        /// <param name="endX">Абсцисса конечной точки.</param>
        /// <param name="endY">Ордината конечной точки.</param>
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

        /// <summary>
        /// Выдавливает эскиз симметрично относительно его плоскости.
        /// </summary>
        /// <param name="sketch">Эскиз.</param>
        /// <param name="depth">Полная глубина выдавливания.</param>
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

        /// <summary>
        /// Вырезает эскиз насквозь в обе стороны от его плоскости.
        /// </summary>
        /// <param name="sketch">Эскиз.</param>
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

        /// <summary>
        /// Проверяет, что ранее полученный объект КОМПАС-3D еще доступен.
        /// </summary>
        /// <returns>True, если КОМПАС-3D запущен и отвечает.</returns>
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
