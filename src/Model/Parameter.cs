namespace Model
{
    using System;

    /// <summary>
    /// Числовой параметр модели с ограничением допустимых значений.
    /// </summary>
    public class Parameter
    {
        /// <summary>
        /// Текущее значение параметра.
        /// </summary>
        private double _value;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Parameter"/>.
        /// </summary>
        /// <param name="minValue">Минимально допустимое значение.</param>
        /// <param name="maxValue">Максимально допустимое значение.</param>
        /// <param name="value">Начальное значение.</param>
        /// <exception cref="ArgumentException">
        /// Минимум больше максимума или начальное значение вне диапазона.
        /// </exception>
        public Parameter(double minValue, double maxValue, double value)
        {
            if (minValue > maxValue)
            {
                throw new ArgumentException(
                    "Минимальное значение не может быть больше максимального.");
            }

            MinValue = minValue;
            MaxValue = maxValue;
            Value = value;
        }

        /// <summary>
        /// Возвращает минимально допустимое значение параметра.
        /// </summary>
        public double MinValue { get; }

        /// <summary>
        /// Возвращает максимально допустимое значение параметра.
        /// </summary>
        public double MaxValue { get; }

        /// <summary>
        /// Возвращает или задает значение параметра.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Значение не является числом или выходит за допустимый диапазон.
        /// </exception>
        public double Value
        {
            get
            {
                return _value;
            }

            set
            {
                if (double.IsNaN(value) || double.IsInfinity(value))
                {
                    throw new ArgumentException("Значение должно быть конечным числом.");
                }

                if (value < MinValue || value > MaxValue)
                {
                    throw new ArgumentException(
                        $"Значение должно быть в диапазоне от {MinValue} до {MaxValue}.");
                }

                _value = value;
            }
        }
    }
}
