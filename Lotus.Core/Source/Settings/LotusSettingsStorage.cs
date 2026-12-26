using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Lotus.Core
{
    /** \addtogroup CoreSettings
    *@{*/
    /// <summary>
    /// Интерфейс хранилища настроек.
    /// </summary>
    public interface ILotusSettingsStorage
    {
        /// <summary>
        /// Наименование компании (по умолчанию <c>"Lotus"</c>).
        /// </summary>
        string CompanyName { get; }

        /// <summary>
        /// Наименование продукта.
        /// </summary>
        string ProductName { get; }

        /// <summary>
        /// Наименование текущей сессии (<c>null</c>, если используется корневой раздел продукта).
        /// </summary>
        string? SessionName { get; }

        /// <summary>
        /// Полный путь к текущему разделу настроек в реестре.
        /// </summary>
        string RegistryPath { get; }

        /// <summary>
        /// Возвращает экземпляр хранилища, привязанный к указанной сессии (или к корню продукта при <c>null</c>).
        /// </summary>
        /// <param name="sessionName">Имя сессии.</param>
        /// <returns>Экземпляр хранилища для указанной сессии.</returns>
        ILotusSettingsStorage ForSession(string? sessionName);

        /// <summary>
        /// Получение списка всех сессий продукта, сохранённых в реестре.
        /// </summary>
        /// <returns>Список имён сессий.</returns>
        IReadOnlyList<string> GetAllSessions();

        /// <summary>
        /// Проверка существования указанной сессии в реестре.
        /// </summary>
        /// <param name="sessionName">Имя сессии.</param>
        /// <returns><c>true</c>, если раздел сессии существует.</returns>
        bool ContainsSession(string sessionName);

        /// <summary>
        /// Полное удаление указанной сессии вместе со всеми её параметрами.
        /// </summary>
        /// <param name="sessionName">Имя сессии.</param>
        /// <returns><c>true</c>, если сессия была найдена и удалена.</returns>
        bool RemoveSession(string sessionName);

        /// <summary>
        /// Добавление нового параметра в текущую сессию. Выбрасывает <see cref="InvalidOperationException"/>, если параметр уже существует.
        /// </summary>
        void Add<T>(string key, T? value);

        /// <summary>
        /// Обновление существующего параметра в текущей сессии. Выбрасывает <see cref="KeyNotFoundException"/>, если параметр не найден.
        /// </summary>
        void Update<T>(string key, T? value);

        /// <summary>
        /// Добавление нового или обновление существующего параметра в текущей сессии.
        /// </summary>
        void AddOrUpdate<T>(string key, T? value);

        /// <summary>
        /// Проверка существования параметра с указанным именем в текущей сессии.
        /// </summary>
        bool Contains(string key);

        /// <summary>
        /// Попытка получения типизированного значения параметра из текущей сессии.
        /// </summary>
        bool TryGet<T>(string key, out T? value);

        /// <summary>
        /// Попытка получения записи параметра (<see cref="SettingItem"/>) из текущей сессии.
        /// </summary>
        bool TryGet(string key, [NotNullWhen(true)] out SettingItem? item);

        /// <summary>
        /// Получение типизированного значения параметра из текущей сессии или значения по умолчанию, если параметр не найден.
        /// </summary>
        T? Get<T>(string key, T? defaultValue = default);

        /// <summary>
        /// Получение записи параметра (<see cref="SettingItem"/>) из текущей сессии или <c>null</c>, если параметр не найден.
        /// </summary>
        SettingItem? Get(string key);

        /// <summary>
        /// Получение сохранённого <see cref="TypeCode"/> параметра в текущей сессии.
        /// </summary>
        TypeCode? GetTypeCode(string key);

        /// <summary>
        /// Поиск всех параметров, в строковом представлении значения (и опционально имени) которых встречается искомая подстрока.
        /// </summary>
        /// <param name="searchText">Искомая подстрока.</param>
        /// <param name="searchInKeys">Искать также в именах параметров (по умолчанию <c>false</c> — поиск только по значениям).</param>
        /// <param name="includeAllSessions">Искать по всем сессиям и корню продукта (по умолчанию <c>false</c> — только в текущей сессии).</param>
        /// <param name="comparison">Режим сравнения строк.</param>
        /// <returns>Список найденных записей с указанием их сессии (<see cref="SettingItem.Session"/>).</returns>
        IReadOnlyList<SettingItem> FindValue(
            string searchText,
            bool searchInKeys = false,
            bool includeAllSessions = false,
            StringComparison comparison = StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Поиск всех параметров, значение которых точно равно указанному.
        /// </summary>
        /// <param name="targetValue">Искомое значение (поддерживается <c>null</c>).</param>
        /// <param name="includeAllSessions">Искать по всем сессиям и корню продукта (по умолчанию <c>false</c>).</param>
        /// <returns>Список найденных записей с указанием их сессии (<see cref="SettingItem.Session"/>).</returns>
        IReadOnlyList<SettingItem> FindExactValue<TValue>(TValue? targetValue, bool includeAllSessions = false);

        /// <summary>
        /// Удаление параметра из текущей сессии.
        /// </summary>
        /// <param name="key">Имя параметра.</param>
        /// <returns><c>true</c>, если параметр был найден и удален.</returns>
        bool Remove(string key);

        /// <summary>
        /// Получение списка имён всех сохранённых параметров текущей сессии.
        /// </summary>
        /// <returns>Список имён всех сохранённых параметров текущей сессии.</returns>
        IReadOnlyList<string> GetAllKeys();

        /// <summary>
        /// Получение всех сохранённых параметров текущей сессии (или всех сессий продукта).
        /// </summary>
        /// <param name="includeAllSessions">Включить параметры из всех сессий и корня продукта.</param>
        /// <returns>Список всех сохранённых параметров текущей сессии (или всех сессий продукта).</returns>
        IReadOnlyList<SettingItem> GetAll(bool includeAllSessions = false);

        /// <summary>
        /// Полная очистка всех параметров в текущей сессии.
        /// </summary>
        void Clear();

        /// <summary>
        /// Экспорт настроек текущей сессии в JSON-строку для резервного копирования.
        /// </summary>
        /// <returns>JSON-строка с настройками.</returns>
        string ExportToJson();

        /// <summary>
        /// Импорт настроек из JSON-строки в текущую сессию.
        /// </summary>
        /// <param name="json">JSON-строка с настройками.</param>
        /// <param name="overwrite">Перезаписать существующие параметры (по умолчанию <c>true</c>).</param>
        void ImportFromJson(string json, bool overwrite = true);
    }
    /**@}*/
}
