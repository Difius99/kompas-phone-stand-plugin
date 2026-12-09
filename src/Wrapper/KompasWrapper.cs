namespace Wrapper
{
    using System;
    using System.Runtime.InteropServices;
    using Kompas6API5;
    using Kompas6Constants3D;

    /// <summary>
    /// Управляет подключением к КОМПАС-3D и выполняет операции с
    /// документом детали и эскизами.
    /// </summary>
    public class KompasWrapper
    {
        /// <summary>
        /// Идентификатор COM-приложения КОМПАС-3D для подключения через
        /// API 5.
        /// </summary>
        private const string KompasProgId = "KOMPAS.Application.5";

        /// <summary>
        /// Код основной линии для отрезков и дуг эскиза.
        /// </summary>
        private const int MainLineStyle = 1;

        /// <summary>
        /// COM-ссылка на приложение КОМПАС-3D.
        /// </summary>
        private KompasObject _kompas;

        /// <summary>
        /// Основная часть документа детали, в которой создаются операции.
        /// </summary>
        private ksPart _part;

        /// <summary>
        /// Определение эскиза, открытого для редактирования.
        /// </summary>
        private ksSketchDefinition _sketchDefinition;

        /// <summary>
        /// Двумерный документ для построения геометрии текущего эскиза.
        /// </summary>
        private ksDocument2D _sketchDocument;

        /// <summary>
        /// Подключается к работающему КОМПАС-3D или запускает его и
        /// активирует API.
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
        /// Создаёт документ детали и выбирает его основную часть для
        /// построения.
        /// </summary>
        public void CreateDocument()
        {
            ksDocument3D document = (ksDocument3D)_kompas.Document3D();
            document.Create(false, true);
            _part = (ksPart)document.GetPart((short)Part_Type.pTop_Part);
        }

        /// <summary>
        /// Создаёт эскиз на базовой плоскости детали и открывает его для
        /// редактирования.
        /// </summary>
        /// <param name="plane">Базовая плоскость детали.</param>
        /// <returns>
        /// Созданный эскиз для последующих операций с деталью.
        /// </returns>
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
        /// Строит отрезок между двумя точками текущего эскиза.
        /// </summary>
        /// <param name="x1">Координата X начала отрезка, мм.</param>
        /// <param name="y1">Координата Y начала отрезка, мм.</param>
        /// <param name="x2">Координата X конца отрезка, мм.</param>
        /// <param name="y2">Координата Y конца отрезка, мм.</param>
        public void DrawLine(double x1, double y1, double x2, double y2)
        {
            _sketchDocument.ksLineSeg(x1, y1, x2, y2, MainLineStyle);
        }

        /// <summary>
        /// Строит дугу против часовой стрелки в текущем эскизе.
        /// </summary>
        /// <param name="centerX">Координата X центра дуги, мм.</param>
        /// <param name="centerY">Координата Y центра дуги, мм.</param>
        /// <param name="radius">Радиус дуги, мм.</param>
        /// <param name="startX">Координата X начала дуги, мм.</param>
        /// <param name="startY">Координата Y начала дуги, мм.</param>
        /// <param name="endX">Координата X конца дуги, мм.</param>
        /// <param name="endY">Координата Y конца дуги, мм.</param>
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
        /// Выдавливает профиль симметрично относительно плоскости эскиза.
        /// </summary>
        /// <param name="sketch">Эскиз с замкнутым профилем.</param>
        /// <param name="depth">Глубина выдавливания, мм.</param>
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
        /// Вырезает профиль эскиза насквозь в обоих направлениях.
        /// </summary>
        /// <param name="sketch">Эскиз с замкнутым профилем.</param>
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
        /// Проверяет доступность приложения через сохранённую COM-ссылку.
        /// </summary>
        /// <returns>
        /// Истина, если КОМПАС-3D отвечает на обращение.
        /// </returns>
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
