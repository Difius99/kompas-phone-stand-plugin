namespace Model
{
    using System;

    public class Parameter
    {
        private double _value;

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

        public double MinValue { get; }

        public double MaxValue { get; }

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
