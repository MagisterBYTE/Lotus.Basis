#if UNITY_2017_1_OR_NEWER
using System;

using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreUnity
    *@{*/
    /// <summary>
    /// Сервис для хранения глобальных системных и пользовательских настроек системы Lotus
    /// </summary>
    [Serializable]
    [CreateAssetMenu(fileName = SYSTEM_SETTINGS_SERVICE_NAME, menuName = "Lotus/Core/System Settings Service")]
    public class LotusSystemSettingsService : ScriptableObject
    {
        #region Constants
        /// <summary>
        /// Имя файла сервиса
        /// </summary>
        public const string SYSTEM_SETTINGS_SERVICE_NAME = "SystemSettingsService";

        /// <summary>
        /// Ширина экрана по умолчанию при отсутствии ассета настроек
        /// </summary>
        public const int DEFAULT_DESIGN_WIDTH = 1920;

        /// <summary>
        /// Высота экрана по умолчанию при отсутствии ассета настроек
        /// </summary>
        public const int DEFAULT_DESIGN_HEIGHT = 1080;
        #endregion

        #region Static fields
        internal static LotusSystemSettingsService _instance;
        #endregion

        #region Static properties
        /// <summary>
        /// Глобальный экземпляр сервиса
        /// </summary>
        /// <remarks>
        /// Если ассет настроек не найден в папке Resources, создается временный экземпляр в памяти
        /// во избежание NullReferenceException при запуске подсистем.
        /// </remarks>
        public static LotusSystemSettingsService Instance
        {
            get
            {
                if (_instance == null)
                {
                    var path = XCoreSettings.ResourcesData + SYSTEM_SETTINGS_SERVICE_NAME;
                    _instance = Resources.Load<LotusSystemSettingsService>(path);

                    if (_instance == null)
                    {
                        Debug.LogWarningFormat(
                            "[LotusSystemSettingsService] Ассет настроек не найден по пути 'Resources/{0}'. Используется временный экземпляр в памяти.",
                            path);

                        _instance = CreateInstance<LotusSystemSettingsService>();
                        _instance.hideFlags = HideFlags.HideAndDontSave;
                        _instance._designWidth = DEFAULT_DESIGN_WIDTH;
                        _instance._designHeight = DEFAULT_DESIGN_HEIGHT;
                    }
                }

                return _instance;
            }
        }

        /// <summary>
        /// Статус наличия загруженного экземпляра сервиса
        /// </summary>
        public static bool IsCreatedInstance
        {
            get { return _instance != null; }
        }
        #endregion

        #region Static methods
        /// <summary>
        /// Сброс статической ссылки при отключенном Domain Reload (Fast Enter Play Mode)
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            _instance = null;
        }

        /// <summary>
        /// Получение актуального размера окна игры
        /// </summary>
        /// <returns>Размер окна в пикселях</returns>
        internal static Vector2 GetSizeOfMainGameView()
        {
#if UNITY_EDITOR
            var size = UnityEditor.Handles.GetMainGameViewSize();
            if (size.x > 0f && size.y > 0f)
            {
                return size;
            }
#endif
            return new Vector2(Screen.width, Screen.height);
        }
        #endregion

        #region Fields
        // Основные параметры
        [SerializeField]
        internal int _designWidth = DEFAULT_DESIGN_WIDTH;
        [SerializeField]
        internal int _designHeight = DEFAULT_DESIGN_HEIGHT;

        // Данные в режиме редактора
#if UNITY_EDITOR
        [SerializeField]
        internal bool _expandedDesign;
#endif
        #endregion

        #region Properties
        //
        // ПАРАМЕТРЫ РАЗРАБОТКИ
        //
        /// <summary>
        /// Текущая ширина экрана
        /// </summary>
        public float ScreenWidth
        {
            get
            {
#if UNITY_EDITOR
                if (!UnityEditor.EditorApplication.isPlaying && _designWidth > 0)
                {
                    return _designWidth;
                }
#endif
                return Screen.width;
            }
        }

        /// <summary>
        /// Текущая высота экрана
        /// </summary>
        public float ScreenHeight
        {
            get
            {
#if UNITY_EDITOR
                if (!UnityEditor.EditorApplication.isPlaying && _designHeight > 0)
                {
                    return _designHeight;
                }
#endif
                return Screen.height;
            }
        }

        /// <summary>
        /// Ширина экрана при разработке
        /// </summary>
        /// <remarks>
        /// Применяется для последующего вычисления актуального масштаба экрана и корректировки
        /// местоположения двухмерных элементов графического интерфейса
        /// </remarks>
        public int DesignWidth
        {
            get { return _designWidth; }
            set { _designWidth = value; }
        }

        /// <summary>
        /// Высота экрана при разработке
        /// </summary>
        /// <remarks>
        /// Применяется для последующего вычисления актуального масштаба экрана и корректировки
        /// местоположения двухмерных элементов графического интерфейса
        /// </remarks>
        public int DesignHeight
        {
            get { return _designHeight; }
            set { _designHeight = value; }
        }

        /// <summary>
        /// Масштаб ширины экрана по отношению к ширине экрана при разработке
        /// </summary>
        public float ScaledScreenX
        {
            get
            {
                if (_designWidth <= 0)
                {
                    return 1.0f;
                }

#if UNITY_EDITOR
                if (UnityEditor.EditorApplication.isPlaying)
                {
                    return GetSizeOfMainGameView().x / _designWidth;
                }

                return 1.0f;
#else
                return (float)Screen.width / _designWidth;
#endif
            }
        }

        /// <summary>
        /// Масштаб высоты экрана по отношению к высоте экрана при разработке
        /// </summary>
        public float ScaledScreenY
        {
            get
            {
                if (_designHeight <= 0)
                {
                    return 1.0f;
                }

#if UNITY_EDITOR
                if (UnityEditor.EditorApplication.isPlaying)
                {
                    return GetSizeOfMainGameView().y / _designHeight;
                }

                return 1.0f;
#else
                return (float)Screen.height / _designHeight;
#endif
            }
        }

        /// <summary>
        /// Средний коэффициент масштаба
        /// </summary>
        public float ScaledScreenAverage
        {
            get { return (ScaledScreenX + ScaledScreenY) / 2f; }
        }
        #endregion

        #region Unity events
        /// <summary>
        /// Включение сервиса
        /// </summary>
        public void OnEnable()
        {
            if (_designWidth <= 0)
            {
                _designWidth = DEFAULT_DESIGN_WIDTH;
            }

            if (_designHeight <= 0)
            {
                _designHeight = DEFAULT_DESIGN_HEIGHT;
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Первичное создание сервиса
        /// </summary>
        public void Create()
        {
            _designWidth = DEFAULT_DESIGN_WIDTH;
            _designHeight = DEFAULT_DESIGN_HEIGHT;
        }

        /// <summary>
        /// Первичная безопасная инициализация несериализуемых данных
        /// </summary>
        public void Init()
        {
        }

        /// <summary>
        /// Принудительный сброс записанных данных на диск
        /// </summary>
        public void Flush()
        {
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.AssetDatabase.SaveAssets();
#endif
        }
        #endregion
    }
    /**@}*/
}
#endif
