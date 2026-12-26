using System;

namespace Lotus.Core
{
    /**
     * \defgroup CoreSettings Подсистема настроек
     * \ingroup Core
     * \brief Подсистема настроек проект или приложения.
     * @{
     */
    /// <summary>
    /// Запись параметра в хранилище настроек с информацией о сессии и типе (<see cref="TypeCode"/>).
    /// </summary>
    public sealed class SettingItem
    {
        /// <summary>
        /// Имя сессии, к которой относится параметр (<c>null</c> для общих настроек).
        /// </summary>
        public string? Session { get; init; }

        /// <summary>
        /// Имя параметра.
        /// </summary>
        public string Key { get; init; } = string.Empty;

        /// <summary>
        /// Код типа сохранённого значения (<see cref="TypeCode.Empty"/> соответствует <c>null</c>).
        /// </summary>
        public TypeCode Type { get; init; }

        /// <summary>
        /// Десериализованное значение параметра (или <c>null</c>).
        /// </summary>
        public object? Value { get; init; }

        /// <summary>
        /// Возвращает строковое представление записи.
        /// </summary>
        public override string ToString()
        {
            var sessionPrefix = string.IsNullOrEmpty(Session) ? "[Global]" : $"[{Session}]";
            return $"{sessionPrefix} {Key} ({Type}) = {Value ?? "null"}";
        }
    }
    /**@}*/
}
