using System;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core
{
    /**
     * \defgroup CoreStorage Хранилища данных
     * \ingroup Core
     * \brief Хранилища данных представляет собой совокупность всех доступных репозиториев и определяет место и 
        способ хранения данных.
     * @{
     */
    /// <summary>
    /// Определение интерфейса для реализации хранилища данных (паттерн Unit of Work).
    /// </summary>
    public interface ILotusStorage
    {
        /// <summary>
        /// Данные связывания хранилища с источником (строка подключения, базовый URL API и т.д.).
        /// </summary>
        string ConnectingData { get; set; }

        /// <summary>
        /// Статус, указывающий на то, что в хранилище есть несохранённые изменения.
        /// </summary>
        bool NeedSaved { get; }

        /// <summary>
        /// Структура хранилища.
        /// </summary>
        ILotusStorageStructure IStructure { get; }

        /// <summary>
        /// Получить репозиторий указанной сущности.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Тип ключа сущности.</typeparam>
        /// <returns>Репозиторий или <c>null</c>, если указанная сущность не найдена.</returns>
        ILotusRepository<TEntity, TKey>? GetRepository<TEntity, TKey>()
            where TEntity : class, ILotusIdentifierId<TKey>
            where TKey : notnull, IEquatable<TKey>;

        /// <summary>
        /// Сохранить все изменения в хранилище.
        /// </summary>
        /// <returns>Количество сохранённых изменений.</returns>
        int SaveChanges();

        /// <summary>
        /// Асинхронно сохранить все изменения в хранилище.
        /// </summary>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Количество сохранённых изменений.</returns>
        ValueTask<int> SaveChangesAsync(CancellationToken token = default);
    }
    /**@}*/
}