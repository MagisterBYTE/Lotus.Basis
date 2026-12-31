#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using Lotus.Core.Inspector;
using Lotus.Core.Serialization;

using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityTween
    *@{*/
    /// <summary>
    /// Класс для хранения анимационной кривой
    /// </summary>
    [Serializable]
    public class CTweenCurveData : ILotusSupportViewInspector
    {
        #region Fields
        // Основные параметры
        [SerializeField]
        [JsonIgnore]
        [LotusDisplayName(nameof(Name))]
        [LotusColumn(35)]
        internal string _name;

        [SerializeField]
        [JsonIgnore]
        [LotusDisplayName(nameof(Curve))]
        [LotusColumn(60)]
        internal AnimationCurve _curve;

        // Данные в режиме редактора
#if UNITY_EDITOR
        [SerializeField]
        [JsonIgnore]
        [HideInInspector]
        internal bool _expanded;
#endif
        #endregion

        #region Properties
        /// <summary>
        /// Имя анимационной кривой
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// Анимационная кривая содержащая ключи. Время и значения должны быть в пределах от 0 до 1
        /// </summary>
        public AnimationCurve Curve
        {
            get { return _curve; }
            set { _curve = value; }
        }

        /// <summary>
        /// Длина времени (по умолчанию равна 1)
        /// </summary>
        [JsonIgnore]
        public float TimeLength
        {
            get { return _curve[_curve.length - 1].time; }
        }

        /// <summary>
        /// Отображаемое имя типа в инспекторе свойств.
        /// </summary>
        public string InspectorTypeName
        {
            get { return nameof(CTweenCurveData); }
        }

        /// <summary>
        /// Отображаемое имя объекта в инспекторе свойств.
        /// </summary>
        public string InspectorObjectName
        {
            get { return string.IsNullOrEmpty(_name) ? InspectorTypeName : _name; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями
        /// </summary>
        public CTweenCurveData()
        {
            _name = string.Empty;
            _curve = AnimationCurve.Linear(0, 0, 1, 1);
        }
        #endregion
    }

    /// <summary>
    /// Хранилище (ресурс) анимационных кривых
    /// </summary>
    /// <remarks>
    /// Ресурс представляет методы добавления, удаления анимационных кривых, доступ к кривой по индексу, вычисление
    /// значения кривой по ключу времени, а также методы по сохранению данных всех анимационных кривых в файл JSON и
    /// последующей загрузки
    /// </remarks>
    [Serializable]
    [CreateAssetMenu(fileName = TWEEN_CURVE_STORAGE_NAME, menuName = "Lotus/Core/Tween Curve Storage")]
    [LotusDescriptionType("Хранилище(ресурс) анимационных кривых")]
    public class LotusTweenCurveStorage : ScriptableObject, ILotusResourceable
    {
        #region Constants
        /// <summary>
        /// Системное имя хранилища анимационных кривых
        /// </summary>
        public const string TWEEN_CURVE_STORAGE_NAME = "TweenCurveStorage";
        #endregion

        #region Static fields
        internal static LotusTweenCurveStorage _instance;
        internal static bool _jsonConvertersReady;
        #endregion

        #region Static properties
        /// <summary>
        /// Системный экземпляр хранилища анимационных кривых
        /// </summary>
        /// <remarks>
        /// Если ассет не найден в папке Resources, создается временный экземпляр в памяти
        /// с набором кривых по функциям плавности.
        /// </remarks>
        public static LotusTweenCurveStorage Instance
        {
            get
            {
                if (_instance == null)
                {
                    var path = XCoreSettings.ResourcesTween + TWEEN_CURVE_STORAGE_NAME;
                    _instance = Resources.Load<LotusTweenCurveStorage>(path);

                    if (_instance == null)
                    {
                        Debug.LogWarningFormat(
                            "[LotusTweenCurveStorage] Системное хранилище не найдено по пути 'Resources/{0}'. Используется временный экземпляр в памяти.",
                            path);

                        _instance = CreateInstance<LotusTweenCurveStorage>();
                        _instance.hideFlags = HideFlags.HideAndDontSave;
                        _instance.Create();
                    }
                    else
                    {
                        _instance.Init();
                    }
                }

                return _instance;
            }
        }

        /// <summary>
        /// Статус наличия загруженного экземпляра хранилища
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
            _jsonConvertersReady = false;
        }
        #endregion

        #region Fields
        [LotusHeaderGroupBox("Curve Data")]
        [SerializeField]
        [LotusDisplayName("Curves")]
        [LotusReorderable]
        [LotusInLine]
        internal List<CTweenCurveData> _curves;
        #endregion

        #region Properties
        /// <summary>
        /// Список анимационных кривых
        /// </summary>
        public List<CTweenCurveData> Curves
        {
            get { return _curves; }
            set { _curves = value; }
        }

        /// <summary>
        /// Количество анимационных кривых
        /// </summary>
        public int Count
        {
            get { return _curves.Count; }
        }

        /// <summary>
        /// Список имен анимационных кривых
        /// </summary>
        public string[] ListNames
        {
            get
            {
                var names = new string[_curves.Count];

                for (var i = 0; i < _curves.Count; i++)
                {
                    names[i] = _curves[i].Name;
                }

                return names;
            }
        }
        #endregion

        #region ILotusResourceable methods
        /// <summary>
        /// Первичное создание хранилища анимационных кривых
        /// </summary>
        public void Create()
        {
            if (_curves == null)
            {
                _curves = new List<CTweenCurveData>();
            }

            if (_curves.Count == 0)
            {
                FillDefaultEasingCurves();
            }
        }

        /// <summary>
        /// Первичная безопасная инициализация несериализуемых данных
        /// </summary>
        public void Init()
        {
            if (_curves == null)
            {
                _curves = new List<CTweenCurveData>();
            }
        }

        /// <summary>
        /// Принудительный сброс записанных данных на диск
        /// </summary>
        public void Flush()
        {
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Заполнение хранилища кривыми, соответствующими функциям плавности
        /// </summary>
        [LotusMethodCall("Fill default easing curves")]
        public void FillDefaultEasingCurves()
        {
            if (_curves == null)
            {
                _curves = new List<CTweenCurveData>();
            }

            _curves.Clear();

            var easingTypes = (TEasingType[])Enum.GetValues(typeof(TEasingType));
            for (var i = 0; i < easingTypes.Length; i++)
            {
                var curveData = new CTweenCurveData
                {
                    Name = easingTypes[i].ToString(),
                    Curve = CreateCurveFromEasing(easingTypes[i])
                };
                _curves.Add(curveData);
            }
        }

        /// <summary>
        /// Добавление новой анимационной кривой для хранения
        /// </summary>
        public void AddCurve()
        {
            _curves.Add(new CTweenCurveData());
        }

        /// <summary>
        /// Удаления анимационной кривой
        /// </summary>
        /// <param name="index">Индекс удаляемой кривой</param>
        public void RemoveCurve(int index)
        {
            _curves.RemoveAt(index);
        }

        /// <summary>
        /// Вычисление значения на кривой
        /// </summary>
        /// <param name="index">Индекс кривой</param>
        /// <param name="time">Время в диапазоне от 0 до 1</param>
        /// <returns>Соответствующие значение</returns>
        public float Evaluate(int index, float time)
        {
            return _curves[index]._curve.Evaluate(time);
        }

        /// <summary>
        /// Вычисление значения на кривой
        /// </summary>
        /// <param name="curveName">Имя анимационной кривой</param>
        /// <param name="time">Время в диапазоне от 0 до 1</param>
        /// <returns>Соответствующие значение</returns>
        public float Evaluate(string curveName, float time)
        {
            var curveStorages = Curves;

            for (var i = 0; i < curveStorages.Count; i++)
            {
                if (curveStorages[i].Name == curveName)
                {
                    return curveStorages[i]._curve.Evaluate(time);
                }
            }

            return 0f;
        }

        /// <summary>
        /// Получение индекса кривой по имени
        /// </summary>
        /// <param name="curveName">Имя анимационной кривой</param>
        /// <returns>Индекс анимационной кривой</returns>
        public int GetIndexCurve(string curveName)
        {
            var result = 0;
            var curveStorages = Curves;

            for (var i = 0; i < curveStorages.Count; i++)
            {
                if (curveStorages[i].Name == curveName)
                {
                    result = i;
                    break;
                }
            }

            return result;
        }

        /// <summary>
        /// Получение времени анимационной кривой
        /// </summary>
        /// <param name="index">Индекс анимационной кривой</param>
        /// <returns>Время</returns>
        public float GetTimeCurve(int index)
        {
            return Curves[index].Curve[Curves[index].Curve.length - 1].time;
        }

        /// <summary>
        /// Получение времени анимационной кривой
        /// </summary>
        /// <param name="curveName">Имя анимационной кривой</param>
        /// <returns>Время</returns>
        public float GetTimeCurve(string curveName)
        {
            var curveStorages = Curves;

            for (var i = 0; i < curveStorages.Count; i++)
            {
                if (curveStorages[i].Name == curveName)
                {
                    return curveStorages[i].Curve[curveStorages[i].Curve.length - 1].time;
                }
            }

            return 1f;
        }

        /// <summary>
        /// Сохранение списка анимационных кривых в отдельный файл JSON
        /// </summary>
        /// <param name="fileName">Имя файла</param>
        [LotusHeaderGroupBox("Curve Manager")]
        [LotusMethodCall("Save to file JSON")]
        [LotusMethodArgFile("json", TWEEN_CURVE_STORAGE_NAME)]
        public void Save(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return;
            }

            EnsureJsonConverters();
            SerializationDispatcher.SaveToFile(NormalizeJsonPath(fileName), _curves);
        }

        /// <summary>
        /// Загрузка новых анимационных кривых из текстового ресурса JSON
        /// </summary>
        /// <param name="fileAsset">Текстовый ресурс - данные в формате JSON</param>
        [LotusMethodCall("Load new from JSON")]
        public void LoadNew(TextAsset fileAsset)
        {
            if (fileAsset == null)
            {
                return;
            }

            var loaded = LoadCurvesFromJson(fileAsset.text);
            if (loaded != null)
            {
                _curves = loaded;
            }
        }

        /// <summary>
        /// Загрузка новых анимационных кривых из файла JSON
        /// </summary>
        /// <param name="fileName">Имя файла</param>
        [LotusMethodCall("Load new from file JSON")]
        [LotusMethodArgFile("json", TWEEN_CURVE_STORAGE_NAME)]
        public void LoadNew(string fileName)
        {
            if (string.IsNullOrEmpty(fileName) || fileName.IsExists() == false)
            {
                return;
            }

            EnsureJsonConverters();
            var loaded = SerializationDispatcher.LoadFromFile<List<CTweenCurveData>>(NormalizeJsonPath(fileName));
            if (loaded != null)
            {
                _curves = loaded;
            }
        }

        /// <summary>
        /// Загрузка(добавление) анимационных кривых из текстового ресурса JSON
        /// </summary>
        /// <param name="fileAsset">Текстовый ресурс - данные в формате JSON</param>
        [LotusMethodCall("Load add from JSON")]
        public void LoadAdd(TextAsset fileAsset)
        {
            if (fileAsset == null)
            {
                return;
            }

            var loaded = LoadCurvesFromJson(fileAsset.text);
            if (loaded != null)
            {
                if (_curves == null)
                {
                    _curves = new List<CTweenCurveData>();
                }

                _curves.AddRange(loaded);
            }
        }

        /// <summary>
        /// Загрузка(добавление) анимационных кривых из файла JSON
        /// </summary>
        /// <param name="fileName">Имя файла</param>
        [LotusMethodCall("Load add from file JSON")]
        [LotusMethodArgFile("json", TWEEN_CURVE_STORAGE_NAME)]
        public void LoadAdd(string fileName)
        {
            if (string.IsNullOrEmpty(fileName) || fileName.IsExists() == false)
            {
                return;
            }

            EnsureJsonConverters();
            var loaded = SerializationDispatcher.LoadFromFile<List<CTweenCurveData>>(NormalizeJsonPath(fileName));
            if (loaded == null)
            {
                return;
            }

            if (_curves == null)
            {
                _curves = new List<CTweenCurveData>();
            }

            _curves.AddRange(loaded);
        }
        #endregion

        #region Private methods
        private static void EnsureJsonConverters()
        {
            if (_jsonConvertersReady)
            {
                return;
            }

            SerializationDispatcher.Json.AddUnityConverters(compactStrings: false);
            _jsonConvertersReady = true;
        }

        private static string NormalizeJsonPath(string fileName)
        {
            if (fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                return fileName;
            }

            return fileName + ".json";
        }

        private static List<CTweenCurveData> LoadCurvesFromJson(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }

            EnsureJsonConverters();
            return SerializationDispatcher.Json.DeserializeFromString<List<CTweenCurveData>>(json);
        }

        private static AnimationCurve CreateCurveFromEasing(TEasingType easingType)
        {
            var sampleCount = GetSampleCount(easingType);
            var keys = new Keyframe[sampleCount];

            for (var i = 0; i < sampleCount; i++)
            {
                var time = sampleCount == 1 ? 0f : (float)i / (sampleCount - 1);
                keys[i] = new Keyframe(time, EvaluateEasing(easingType, time));
            }

            for (var i = 0; i < sampleCount; i++)
            {
                var tangent = CalculateTangent(keys, i);
                keys[i].inTangent = tangent;
                keys[i].outTangent = tangent;
            }

            var curve = new AnimationCurve(keys)
            {
                preWrapMode = WrapMode.ClampForever,
                postWrapMode = WrapMode.ClampForever
            };
            return curve;
        }

        private static int GetSampleCount(TEasingType easingType)
        {
            switch (easingType)
            {
                case TEasingType.Linear:
                    {
                        return 2;
                    }
                case TEasingType.BackIn:
                case TEasingType.BackOut:
                case TEasingType.BackInOut:
                case TEasingType.ElasticIn:
                case TEasingType.ElasticOut:
                case TEasingType.ElasticInOut:
                case TEasingType.BounceIn:
                case TEasingType.BounceOut:
                case TEasingType.BounceInOut:
                    {
                        return 33;
                    }
                default:
                    {
                        return 17;
                    }
            }
        }

        private static float EvaluateEasing(TEasingType easingType, float time)
        {
            switch (easingType)
            {
                case TEasingType.BounceIn:
                    {
                        return XEasing.BounceIn(0f, 1f, time);
                    }
                case TEasingType.BounceOut:
                    {
                        return XEasing.BounceOut(0f, 1f, time);
                    }
                case TEasingType.BounceInOut:
                    {
                        return XEasing.BounceInOut(0f, 1f, time);
                    }
                default:
                    {
                        return XEasing.Interpolation(0f, 1f, time, easingType);
                    }
            }
        }

        private static float CalculateTangent(Keyframe[] keys, int index)
        {
            if (keys.Length < 2)
            {
                return 0f;
            }

            if (index <= 0)
            {
                return (keys[1].value - keys[0].value) / (keys[1].time - keys[0].time);
            }

            if (index >= keys.Length - 1)
            {
                var last = keys.Length - 1;
                return (keys[last].value - keys[last - 1].value) / (keys[last].time - keys[last - 1].time);
            }

            return (keys[index + 1].value - keys[index - 1].value) / (keys[index + 1].time - keys[index - 1].time);
        }
        #endregion
    }
    /**@}*/
}
#endif
