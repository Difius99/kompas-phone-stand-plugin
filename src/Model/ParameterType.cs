namespace Model
{
    /// <summary>
    /// Изменяемые параметры держателя телефона.
    /// </summary>
    public enum ParameterType
    {
        /// <summary>
        /// Длина основания держателя L, мм.
        /// </summary>
        Length,

        /// <summary>
        /// Ширина основания держателя W, мм.
        /// </summary>
        Width,

        /// <summary>
        /// Высота держателя H, мм.
        /// </summary>
        Height,

        /// <summary>
        /// Угол наклона подставки α, градусы.
        /// </summary>
        Angle,

        /// <summary>
        /// Глубина канавки d, мм.
        /// </summary>
        GrooveDepth,
    }
}
