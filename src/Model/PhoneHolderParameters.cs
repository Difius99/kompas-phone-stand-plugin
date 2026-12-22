namespace Model
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Хранит размеры подставки и проверяет их допустимость с учётом
    /// зависимости глубины паза от высоты основания.
    /// </summary>
    public class PhoneHolderParameters
    {
        /// <summary>
        /// Минимальная глубина канавки как доля высоты основания.
        /// </summary>
        public const double MinGrooveDepthRatio = 0.3;

        /// <summary>
        /// Максимальная глубина канавки как доля высоты основания.
        /// </summary>
        public const double MaxGrooveDepthRatio = 0.7;

        /// <summary>
        /// Радиус скругления углов основания, мм.
        /// </summary>
        public const double CornerRadius = 10;

        /// <summary>
        /// Минимальная толщина перемычки между канавками, мм.
        /// </summary>
        public const double MinWeb = 2;

        /// <summary>
        /// Толщина передней стенки у дна канавки, мм.
        /// </summary>
        public const double FrontWallThickness = 10;

        /// <summary>
        /// Параметры держателя и их допустимые диапазоны по типам.
        /// </summary>
        private readonly Dictionary<ParameterType, Parameter> _parameters;

        /// <summary>
        /// Сообщения об ошибках ввода по типам параметров.
        /// </summary>
        private readonly Dictionary<ParameterType, string> _errors =
            new Dictionary<ParameterType, string>();

        /// <summary>
        /// Задаёт диапазоны и начальные значения параметров
        /// держателя.
        /// </summary>
        public PhoneHolderParameters()
        {
            _parameters = new Dictionary<ParameterType, Parameter>
            {
                { ParameterType.Length, new Parameter(80, 200, 150) },
                { ParameterType.Width, new Parameter(60, 120, 80) },
                { ParameterType.Height, new Parameter(10, 30, 20) },
                { ParameterType.Angle, new Parameter(30, 75, 60) },
                { ParameterType.GrooveDepth, new Parameter(5, 15, 10) },
                { ParameterType.GrooveWidth, new Parameter(6, 16, 10) },
                { ParameterType.FilletRadius, new Parameter(1, 7.5, 2) },
            };
        }

        /// <summary>
        /// Минимальная допустимая глубина паза при текущей высоте
        /// основания.
        /// </summary>
        public double MinGrooveDepth
        {
            get
            {
                return Math.Max(
                    GetParameter(ParameterType.GrooveDepth).MinValue,
                    GetValue(ParameterType.Height) * MinGrooveDepthRatio);
            }
        }

        /// <summary>
        /// Максимальная допустимая глубина паза при текущей высоте
        /// основания.
        /// </summary>
        public double MaxGrooveDepth
        {
            get
            {
                return Math.Min(
                    GetParameter(ParameterType.GrooveDepth).MaxValue,
                    GetValue(ParameterType.Height) * MaxGrooveDepthRatio);
            }
        }

        /// <summary>
        /// Включает скругление обоих контуров основания.
        /// </summary>
        public bool FilletEnabled { get; set; }

        /// <summary>
        /// Максимальный радиус скругления в миллиметрах.
        /// </summary>
        public double MaxFilletRadius => GetValue(ParameterType.Height) / 4;

        /// <summary>
        /// Предел ширины по расстоянию между внутренними стенками
        /// зеркальных канавок. Округляется вниз до сотых миллиметра.
        /// </summary>
        public double MaxGrooveWidth
        {
            get
            {
                double angle = GetValue(ParameterType.Angle) * Math.PI / 180;
                double length = GetValue(ParameterType.Length);
                double height = GetValue(ParameterType.Height);
                double depth = Math.Min(GetValue(ParameterType.GrooveDepth), MaxGrooveDepth);
                double offset = Math.Max(0, depth - (height / 2));
                double limit = (((length / 2) - FrontWallThickness) * Math.Sin(angle))
                    - (offset * Math.Cos(angle)) - (MinWeb / 2);

                // Погрешность sin(30°) не должна исключать точную границу.
                double rounded = Math.Floor((limit * 100) + 1e-9) / 100;
                return Math.Min(GetParameter(ParameterType.GrooveWidth).MaxValue, rounded);
            }
        }

        /// <summary>
        /// Показывает, удовлетворяют ли все параметры ограничениям модели.
        /// </summary>
        public bool IsValid
        {
            get
            {
                foreach (ParameterType type in _parameters.Keys)
                {
                    if (GetError(type).Length > 0)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        /// <summary>
        /// Находит параметр держателя по его типу.
        /// </summary>
        /// <param name="type">Тип параметра держателя.</param>
        /// <returns>
        /// Объект с границами и текущим значением параметра.
        /// </returns>
        public Parameter GetParameter(ParameterType type)
        {
            return _parameters[type];
        }

        /// <summary>
        /// Считывает значение выбранного параметра.
        /// </summary>
        /// <param name="type">Тип параметра держателя.</param>
        /// <returns>Текущее значение параметра.</returns>
        public double GetValue(ParameterType type)
        {
            return _parameters[type].Value;
        }

        /// <summary>
        /// Присваивает значение и снимает прежнюю ошибку ввода либо
        /// сохраняет сообщение об
        /// ошибке.
        /// </summary>
        /// <param name="type">Тип параметра держателя.</param>
        /// <param name="value">Задаваемое значение.</param>
        public void SetValue(ParameterType type, double value)
        {
            try
            {
                _parameters[type].Value = value;
                _errors.Remove(type);
            }
            catch (ArgumentException exception)
            {
                _errors[type] = exception.Message;
            }
        }

        /// <summary>
        /// Проверяет ввод параметра и учитывает зависимость глубины
        /// канавки от высоты.
        /// </summary>
        /// <param name="type">Тип параметра держателя.</param>
        /// <returns>
        /// Сообщение об ошибке или пустая строка, если значение допустимо.
        /// </returns>
        public string GetError(ParameterType type)
        {
            if (type == ParameterType.FilletRadius && !FilletEnabled)
            {
                return string.Empty;
            }

            if (_errors.TryGetValue(type, out string error))
            {
                return error;
            }

            if (type == ParameterType.GrooveWidth && GetValue(type) > MaxGrooveWidth)
            {
                return $"Уменьшите g до {MaxGrooveWidth:0.##} мм или увеличьте L.";
            }

            if (type == ParameterType.FilletRadius && GetValue(type) > MaxFilletRadius)
            {
                return $"Уменьшите R до {MaxFilletRadius} мм или увеличьте H.";
            }

            return type == ParameterType.GrooveDepth
                ? GetGrooveDepthDependencyError()
                : string.Empty;
        }

        /// <summary>
        /// Сопоставляет глубину канавки с пределами для текущей высоты
        /// основания.
        /// </summary>
        /// <returns>
        /// Подсказка по исправлению размеров или пустая строка, если
        /// размеры совместимы.
        /// </returns>
        private string GetGrooveDepthDependencyError()
        {
            double depth = GetValue(ParameterType.GrooveDepth);
            if (depth < MinGrooveDepth)
            {
                return $"d должна быть не меньше {MinGrooveDepth:0.##} мм:"
                    + " увеличьте d или уменьшите H.";
            }

            if (depth > MaxGrooveDepth)
            {
                return $"d должна быть не больше {MaxGrooveDepth:0.##} мм:"
                    + " уменьшите d или увеличьте H.";
            }

            return string.Empty;
        }
    }
}
