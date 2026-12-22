namespace Model
{
    using System;

    /// <summary>
    /// Хранит числовое значение параметра и проверяет его при
    /// присваивании.
    /// </summary>
    public class Parameter
    {
        /// <summary>
        /// Текущее значение параметра в допустимом диапазоне.
        /// </summary>
        private double _value;

        /// <summary>
        /// Создаёт параметр с заданными границами и начальным значением.
        /// </summary>
        /// <param name="minValue">Нижняя граница диапазона.</param>
        /// <param name="maxValue">Верхняя граница диапазона.</param>
        /// <param name="value">Задаваемое значение.</param>
        public Parameter(double minValue, double maxValue, double value)
        {
            if (minValue > maxValue)
            {
                throw new ArgumentException(
                    "Минимальное значение не может быть больше " +
                        "максимального.");
            }

            MinValue = minValue;
            MaxValue = maxValue;
            Value = value;
        }

        /// <summary>
        /// Нижняя граница допустимого диапазона включительно.
        /// </summary>
        public double MinValue { get; }

        /// <summary>
        /// Верхняя граница допустимого диапазона включительно.
        /// </summary>
        public double MaxValue { get; }

        /// <summary>
        /// Текущее значение параметра в пределах заданного диапазона.
        /// </summary>
        public double Value
        {
            get
            {
                return _value;
            }

            set
            {
                if (double.IsNaN(value))
                {
                    throw new ArgumentException("Введите число.");
                }

                if (double.IsInfinity(value))
                {
                    throw new ArgumentException(
                        "Значение должно быть конечным числом.");
                }

                if (value < MinValue || value > MaxValue)
                {
                    throw new ArgumentException(
                        "Значение должно быть в диапазоне от " +
                            $"{MinValue} до {MaxValue}.");
                }

                _value = value;
            }
        }
    }
}
