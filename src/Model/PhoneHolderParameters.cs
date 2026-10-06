namespace Model
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Параметры держателя телефона и правила их проверки.
    /// </summary>
    public class PhoneHolderParameters
    {
        /// <summary>
        /// Минимальное отношение глубины канавки к высоте держателя.
        /// </summary>
        public const double MinGrooveDepthRatio = 0.3;

        /// <summary>
        /// Максимальное отношение глубины канавки к высоте держателя.
        /// </summary>
        public const double MaxGrooveDepthRatio = 0.7;

        /// <summary>
        /// Параметры держателя, сгруппированные по типу.
        /// </summary>
        private readonly Dictionary<ParameterType, Parameter> _parameters;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="PhoneHolderParameters"/>
        /// значениями по умолчанию.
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
        /// Возвращает минимальную глубину канавки с учетом высоты держателя.
        /// </summary>
        public double MinGrooveDepth
        {
            get
            {
                return Math.Max(
                    _parameters[ParameterType.GrooveDepth].MinValue,
                    GetValue(ParameterType.Height) * MinGrooveDepthRatio);
            }
        }

        /// <summary>
        /// Возвращает максимальную глубину канавки с учетом высоты держателя.
        /// </summary>
        public double MaxGrooveDepth
        {
            get
            {
                return Math.Min(
                    _parameters[ParameterType.GrooveDepth].MaxValue,
                    GetValue(ParameterType.Height) * MaxGrooveDepthRatio);
            }
        }

        /// <summary>
        /// Возвращает описание нарушения зависимости глубины канавки
        /// от высоты держателя или пустую строку, если зависимость соблюдена.
        /// </summary>
        public string GrooveDepthError
        {
            get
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

        /// <summary>
        /// Возвращает значение, показывающее, допускают ли параметры построение модели.
        /// </summary>
        public bool IsValid
        {
            get
            {
                return GrooveDepthError.Length == 0;
            }
        }

        /// <summary>
        /// Возвращает параметр указанного типа.
        /// </summary>
        /// <param name="type">Тип параметра.</param>
        /// <returns>Параметр с ограничениями и значением.</returns>
        public Parameter GetParameter(ParameterType type)
        {
            return _parameters[type];
        }

        /// <summary>
        /// Возвращает значение параметра указанного типа.
        /// </summary>
        /// <param name="type">Тип параметра.</param>
        /// <returns>Значение параметра.</returns>
        public double GetValue(ParameterType type)
        {
            return _parameters[type].Value;
        }

        /// <summary>
        /// Задает значение параметра указанного типа.
        /// </summary>
        /// <param name="type">Тип параметра.</param>
        /// <param name="value">Новое значение.</param>
        /// <exception cref="ArgumentException">Значение вне допустимого диапазона.</exception>
        public void SetValue(ParameterType type, double value)
        {
            _parameters[type].Value = value;
        }
    }
}
