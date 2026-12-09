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
        /// Ширина канавки для телефона, мм.
        /// </summary>
        public const double GrooveWidth = 10;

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
        /// Задаёт диапазоны и начальные значения пяти параметров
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
            if (_errors.TryGetValue(type, out string error))
            {
                return error;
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
