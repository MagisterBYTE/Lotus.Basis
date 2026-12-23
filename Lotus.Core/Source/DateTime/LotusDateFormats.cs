namespace Lotus.Core
{
    /** \addtogroup CoreDateTime
    *@{*/
    /// <summary>
    /// Статический класс для форматов даты.
    /// </summary>
    public static class XDateFormats
    {
        /// <summary>
        /// Формат даты по умолчанию.
        /// </summary>
        public const string Default = "dd.MM.yyyy";

        /// <summary>
        /// Формат даты для GraphQL и истории.
        /// </summary>
        public const string History = "MM/dd/yyyy";

        /// <summary>
        /// Формат даты ISO 8601.
        /// </summary>
        public const string Iso = "yyyy-MM-dd";
    }

    /// <summary>
    /// Статический класс для форматов времени.
    /// </summary>
    public static class XTimeFormats
    {
        /// <summary>
        /// Формат времени по умолчанию.
        /// </summary>
        public const string Default = "HH:mm";

        /// <summary>
        /// Полный формат времени с секундами.
        /// </summary>
        public const string Full = "HH:mm:ss";
    }
    /**@}*/
}
