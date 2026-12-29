#if UNITY_2017_1_OR_NEWER && !UNITY_7000_0_OR_NEWER
using System;

namespace Lotus.Core
{
    #if UNITY_7000_0_OR_NEWER
    using NoAutoStaticsCleanupAttribute = Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanupAttribute;
    #else
    using NoAutoStaticsCleanupAttribute = Lotus.Core.LotusNoAutoStaticsCleanupAttribute;
    #endif

    /** \addtogroup CoreUnityTypes
    *@{*/
    /// <summary>
    /// Заглушка атрибута NoAutoStaticsCleanup для версий Unity младше 7.
    /// </summary>
    /// <remarks>
    /// Позволяет помечать статические члены тем же именем атрибута в версиях Unity,
    /// где отсутствует Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanupAttribute.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Event,
        Inherited = false, AllowMultiple = false)]
    public sealed class LotusNoAutoStaticsCleanupAttribute : Attribute
    {
        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса предустановленными данными.
        /// </summary>
        public LotusNoAutoStaticsCleanupAttribute()
        {
        }
        #endregion
    }
    /**@}*/
}
#endif
