#if UNITY_2017_1_OR_NEWER
using System;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
     * @{
     */

    /// <summary>
    /// Объём системных компонентов Unity, сохраняемых в снимке сущности сцены.
    /// </summary>
    /// <remarks>
    /// Набор флагов задаётся на <see cref="LotusSerializableEntity"/> и определяет,
    /// какие встроенные компоненты объекта попадут в <see cref="SceneSnapshot"/>.
    /// Пользовательские компоненты с <see cref="ILotusSceneComponentSerializable"/> сохраняются независимо от этих флагов.
    /// </remarks>
    [Flags]
    public enum TSceneSerializationVolume
    {
        /// <summary>
        /// Системные компоненты не сохраняются.
        /// </summary>
        None = 0,

        /// <summary>
        /// Компонент трансформации. Локальный TRS сущности пишется всегда.
        /// </summary>
        Transform = 1,

        /// <summary>
        /// Компоненты рендеринга.
        /// </summary>
        Renderer = 2,

        /// <summary>
        /// Источники света.
        /// </summary>
        Light = 4,

        /// <summary>
        /// Компоненты модели. Сетка в текущей версии не сериализуется.
        /// </summary>
        Model = 8,

        /// <summary>
        /// Камера.
        /// </summary>
        Camera = 16,

        /// <summary>
        /// Трёхмерное физическое тело.
        /// </summary>
        Physics3D = 32,

        /// <summary>
        /// Трёхмерные коллайдеры.
        /// </summary>
        Collider3D = 64,

        /// <summary>
        /// Трёхмерные сочленения.
        /// </summary>
        Joint3D = 128,

        /// <summary>
        /// Двухмерное физическое тело.
        /// </summary>
        Physics2D = 256,

        /// <summary>
        /// Двухмерные коллайдеры.
        /// </summary>
        Collider2D = 512,

        /// <summary>
        /// Двухмерные сочленения.
        /// </summary>
        Joint2D = 1024,

        /// <summary>
        /// Аудиокомпоненты.
        /// </summary>
        Audio = 2048,

        /// <summary>
        /// Компоненты интерфейса и двухмерной графики.
        /// </summary>
        UI = 4096
    }

    /**@}*/
}
#endif
