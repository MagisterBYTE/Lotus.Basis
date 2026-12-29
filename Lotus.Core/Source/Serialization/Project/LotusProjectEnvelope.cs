using System;
using System.IO;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Контейнер-обертка файла проекта, содержащий метаданные и полезную нагрузку.
    /// </summary>
    /// <typeparam name="TData">Тип данных проекта (доменная модель или корневой DTO).</typeparam>
    public sealed class ProjectEnvelope<TData>
    {
        /// <summary>
        /// Версия схемы данных проекта, с которой был записан файл.
        /// </summary>
        public int FormatVersion { get; set; } = 1;

        /// <summary>
        /// Метка времени сохранения в формате UTC.
        /// </summary>
        public DateTime SavedAtUtc { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Необязательное имя или описание проекта в заголовке файла.
        /// </summary>
        public string? ProjectName { get; set; }

        /// <summary>
        /// Основные данные проекта (модель или DTO).
        /// </summary>
        public TData? Data { get; set; }
    }
    /**@}*/
}
