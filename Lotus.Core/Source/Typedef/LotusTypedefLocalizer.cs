using System;

namespace Lotus.Core
{
    /** \addtogroup CoreTypedef
    *@{*/
    /// <summary>
    /// Вспомогательный статический класс для управления локализацией константных объектов.
    /// </summary>
    public static class XTypedefLocalizer
    {
        #region Events
        /// <summary>
        /// Событие глобальной смены языка для обновления привязок интерфейса.
        /// </summary>
        public static event Action? LanguageChanged;
        #endregion

        #region Properties
        /// <summary>
        /// Глобальный делегат для получения локализованной строки по ключу.
        /// </summary>
        public static Func<string, string?>? Localizer { get; set; }
        #endregion

        #region Main methods
        /// <summary>
        /// Разрешение локализованного значения по ключу с возвратом значения по умолчанию.
        /// </summary>
        /// <param name="key">Ключ локализации.</param>
        /// <param name="defaultValue">Значение по умолчанию, если перевод не найден или локализатор не задан.</param>
        /// <returns>Локализованная строка или значение по умолчанию.</returns>
        public static string Resolve(string key, string defaultValue)
        {
            if (Localizer != null && !string.IsNullOrEmpty(key))
            {
                var localized = Localizer(key);
                if (!string.IsNullOrEmpty(localized))
                {
                    return localized;
                }
            }

            return defaultValue;
        }

        /// <summary>
        /// Уведомление всех подписанных объектов о смене текущего языка.
        /// </summary>
        public static void NotifyLanguageChanged()
        {
            LanguageChanged?.Invoke();
        }
        #endregion
    }
    /**@}*/
}
