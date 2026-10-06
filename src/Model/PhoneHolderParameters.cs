namespace Model
{
    using System;
    using System.Collections.Generic;

    public class PhoneHolderParameters
    {
        public const double MinGrooveDepthRatio = 0.3;

        public const double MaxGrooveDepthRatio = 0.7;

        private readonly Dictionary<ParameterType, Parameter> _parameters;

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

        public double MinGrooveDepth
        {
            get
            {
                return Math.Max(
                    GetParameter(ParameterType.GrooveDepth).MinValue,
                    GetValue(ParameterType.Height) * MinGrooveDepthRatio);
            }
        }

        public double MaxGrooveDepth
        {
            get
            {
                return Math.Min(
                    GetParameter(ParameterType.GrooveDepth).MaxValue,
                    GetValue(ParameterType.Height) * MaxGrooveDepthRatio);
            }
        }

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

        public bool IsValid
        {
            get
            {
                return GrooveDepthError.Length == 0;
            }
        }

        public Parameter GetParameter(ParameterType type)
        {
            return _parameters[type];
        }

        public double GetValue(ParameterType type)
        {
            return _parameters[type].Value;
        }

        public void SetValue(ParameterType type, double value)
        {
            _parameters[type].Value = value;
        }
    }
}
