namespace Model
{
    /// <summary>
    /// Определяет, какой геометрический параметр подставки задаётся.
    /// </summary>
    public enum ParameterType
    {
        /// <summary>
        /// Длина основания в миллиметрах.
        /// </summary>
        Length,

        /// <summary>
        /// Ширина основания в миллиметрах.
        /// </summary>
        Width,

        /// <summary>
        /// Высота основания в миллиметрах.
        /// </summary>
        Height,

        /// <summary>
        /// Угол наклона подставки в градусах.
        /// </summary>
        Angle,

        /// <summary>
        /// Глубина паза в миллиметрах.
        /// </summary>
        GrooveDepth,

        /// <summary>
        /// Ширина каждой канавки по нормали к её стенкам, мм.
        /// </summary>
        GrooveWidth,

        /// <summary>
        /// Радиус скругления верхней и нижней кромок основания, мм.
        /// </summary>
        FilletRadius,
    }
}
