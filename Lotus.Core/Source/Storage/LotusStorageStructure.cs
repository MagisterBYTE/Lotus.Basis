using System.Linq;

namespace Lotus.Core
{
    /** \addtogroup CoreStorage
    *@{*/
    /// <summary>
    /// Определение интерфейса для реализации структуры хранилища данных.
    /// </summary>
    public interface ILotusStorageStructure
    {
        /// <summary>
        /// Получить провайдер запросов указанной сущности.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <returns>Провайдер указанной сущности или <c>null</c>, если указанная сущность не найдена в структуре.</returns>
        IQueryable<TEntity>? GetEntities<TEntity>() where TEntity : class;
    }
    /**@}*/
}