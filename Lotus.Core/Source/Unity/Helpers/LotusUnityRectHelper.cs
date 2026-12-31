#if UNITY_2017_1_OR_NEWER
using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityHelpers
    *@{*/
    /// <summary>
    /// Статический класс для расширения функциональности типа Rect
    /// </summary>
    public static class XUnityRect
    {
        #region Main methods
        /// <summary>
        /// Десереализация прямоугольника из строки
        /// </summary>
        /// <param name="data">Строка данных</param>
        /// <returns>Прямоугольник</returns>
        public static Rect DeserializeFromString(string data)
        {
            var rect = new Rect();
            var rectData = data.Split(';');
            rect.x = XNumberConverter.ParseSingle(rectData[0]);
            rect.y = XNumberConverter.ParseSingle(rectData[1]);
            rect.width = XNumberConverter.ParseSingle(rectData[2]);
            rect.height = XNumberConverter.ParseSingle(rectData[3]);
            return rect;
        }

        /// <summary>
        /// Получение прямоугольника образованного пересечением двух прямоугольников
        /// </summary>
        /// <param name="a">Первый прямоугольник</param>
        /// <param name="b">Второй прямоугольник</param>
        /// <returns>Прямоугольник полученный в результате пересечения</returns>
        public static Rect IntersectRect(Rect a, Rect b)
        {
            var x1 = Mathf.Max(a.x, b.x);
            var x2 = Mathf.Min(a.x + a.width, b.x + b.width);
            var y1 = Mathf.Max(a.y, b.y);
            var y2 = Mathf.Min(a.y + a.height, b.y + b.height);

            if (x2 >= x1 && y2 >= y1)
            {
                return new Rect(x1, y1, x2 - x1, y2 - y1);
            }

            return Rect.zero;
        }

        /// <summary>
        /// Получение прямоугольника образованного объединением двух прямоугольников
        /// </summary>
        /// <param name="a">Первый прямоугольник</param>
        /// <param name="b">Второй прямоугольник</param>
        /// <returns>Прямоугольник полученный в результате объединения</returns>
        public static Rect UnionRect(Rect a, Rect b)
        {
            var x1 = Mathf.Min(a.x, b.x);
            var x2 = Mathf.Max(a.x + a.width, b.x + b.width);
            var y1 = Mathf.Min(a.y, b.y);
            var y2 = Mathf.Max(a.y + a.height, b.y + b.height);

            return new Rect(x1, y1, x2 - x1, y2 - y1);
        }

        /// <summary>
        /// Преобразование в объект прямоугольника из базового объекта
        /// </summary>
        /// <remarks>
        /// Метод анализирует реальный тип объекта и пробует соответственным образом выполнить преобразование
        /// </remarks>
        /// <param name="value">Значение</param>
        /// <returns>Прямоугольник</returns>
        public static Rect ToRect(object value)
        {
            if (value is Rect)
            {
                return ((Rect)value);
            }
            else
            {
                if (value is string v)
                {
                    return (DeserializeFromString(v));
                }
                else
                {
                    if (value is RectInt rectInt)
                    {
                        return (new Rect(rectInt.x, rectInt.y, rectInt.width, rectInt.height));
                    }
                }
            }

            return (Rect.zero);
        }
        #endregion
    }

    /// <summary>
    /// Набор прямоугольников расположенных по горизонтали
    /// </summary>
    /// <remarks>
    /// Структура представляющая собой массив прямоугольников расположенным расположенных по горизонтали относительно
    /// друг друга по определённым правила
    /// </remarks>
    public struct TRectSetH
    {
        #region Static methods
        /// <summary>
        /// Получение набора прямоугольников в соответствии с заданной разбивкой
        /// </summary>
        /// <remarks>
        /// Специальный метод для разбивки прямоугольников для отображения полей объекта в одну линию
        /// </remarks>
        /// <param name="totalRect">Общий прямоугольник</param>
        /// <param name="count">Количество элементов списка</param>
        /// <param name="percents">Список процентов ширины для каждого поля</param>
        /// <returns>Набор прямоугольников</returns>
        public static TRectSetH CreateForColumnsFromPercent(Rect totalRect, int count, params float[] percents)
        {
            if (count > 0)
            {
                var rects = new TRectSetH(percents.Length + 1);

                // Считать будем от ширины с минусом по единицы на каждую колонку и минус ширина для вывода индекса
                float indexWidth = 12;
                if (count > 9)
                {
                    indexWidth = 16;
                }
                var totalWidth = totalRect.width - percents.Length - indexWidth;

                rects.Rects[0].x = totalRect.x;
                rects.Rects[0].y = totalRect.y;
                rects.Rects[0].width = indexWidth;
                rects.Rects[0].height = totalRect.height;

                for (var i = 1; i < percents.Length + 1; i++)
                {
                    rects.Rects[i].x = rects.Rects[i - 1].xMax + 1;
                    rects.Rects[i].y = totalRect.y;
                    rects.Rects[i].width = Mathf.Ceil(percents[i - 1] / 100 * totalWidth);
                    rects.Rects[i].height = totalRect.height;
                }

                return (rects);

            }
            else
            {
                return (new TRectSetH(totalRect, percents));
            }
        }
        #endregion

        #region Fields
        /// <summary>
        /// Массив прямоугольников
        /// </summary>
        public readonly Rect[] Rects;
        #endregion

        #region Properties
        /// <summary>
        /// Количество прямоугольников
        /// </summary>
        public int Count
        {
            get { return (Rects.Length); }
        }

        /// <summary>
        /// Значение координаты по X
        /// </summary>
        public float X
        {
            get { return Rects[0].x; }
            set
            {
                Rects[0].x = value;
                for (var i = 1; i < Rects.Length; i++)
                {
                    Rects[i].x = Rects[i - 1].xMax;
                }
            }
        }

        /// <summary>
        /// Значение координаты по Y
        /// </summary>
        public float Y
        {
            get { return (Rects[0].y); }
            set
            {
                for (var i = 0; i < Rects.Length; i++)
                {
                    Rects[i].y = value;
                }
            }
        }

        /// <summary>
        /// Общая ширина прямоугольников
        /// </summary>
        public float Width
        {
            get
            {
                return (Rects[Rects.Length - 1].xMax - Rects[0].x);
            }
            set
            {
            }
        }

        /// <summary>
        /// Высота прямоугольников
        /// </summary>
        public float Height
        {
            get
            {
                return (Rects[0].height);
            }
            set
            {
                for (var i = 0; i < Rects.Length; i++)
                {
                    Rects[i].height = value;
                }
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами
        /// </summary>
        /// <param name="countRect">Количество прямоугольников</param>
        public TRectSetH(int countRect)
        {
            Rects = new Rect[countRect];
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами
        /// </summary>
        /// <param name="totalRect">Общий прямоугольник</param>
        /// <param name="percents">Список процентов ширины для каждого прямоугольника</param>
        public TRectSetH(Rect totalRect, params float[] percents)
        {
            Rects = new Rect[percents.Length];

            Rects[0].x = totalRect.x;
            Rects[0].y = totalRect.y;
            Rects[0].width = Mathf.Ceil(percents[0] / 100 * totalRect.width);
            Rects[0].height = totalRect.height;

            for (var i = 1; i < percents.Length; i++)
            {
                Rects[i].x = Rects[i - 1].xMax + 1;
                Rects[i].y = totalRect.y;
                Rects[i].width = Mathf.Ceil(percents[i] / 100 * totalRect.width);
                Rects[i].height = totalRect.height;
            }
        }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению
        /// </summary>
        /// <returns>Текстовое представление объекта</returns>
        public override string ToString()
        {
            return (string.Format("X:{0},Y:{1},W:{2},H:{3}", X, Y, Width, Height));
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Индексация прямоугольников на основе индекса
        /// </summary>
        /// <param name="index">Индекс прямоугольника</param>
        /// <returns>Прямоугольник</returns>
        public Rect this[int index]
        {
            get
            {
                return (Rects[index]);
            }
            set
            {
                Rects[index].x = value.x;
                Rects[index].y = value.y;
                Rects[index].width = value.width;
                Rects[index].height = value.height;
            }
        }
        #endregion
    }

    /// <summary>
    /// Статический класс для расширения функциональности типа RectInt
    /// </summary>
    public static class XUnityRectInt
    {
        #region Main methods
        /// <summary>
        /// Десереализация прямоугольника из строки
        /// </summary>
        /// <param name="data">Строка данных</param>
        /// <returns>Прямоугольник</returns>
        public static RectInt DeserializeFromString(string data)
        {
            var rect = new RectInt();
            var rectData = data.Split(';');
            rect.x = XNumberConverter.ParseInt(rectData[0]);
            rect.y = XNumberConverter.ParseInt(rectData[1]);
            rect.width = XNumberConverter.ParseInt(rectData[2]);
            rect.height = XNumberConverter.ParseInt(rectData[3]);
            return rect;
        }

        /// <summary>
        /// Получение прямоугольника образованного пересечением двух прямоугольников
        /// </summary>
        /// <param name="a">Первый прямоугольник</param>
        /// <param name="b">Второй прямоугольник</param>
        /// <returns>Прямоугольник полученный в результате пересечения</returns>
        public static RectInt IntersectRect(RectInt a, RectInt b)
        {
            var x1 = Mathf.Max(a.x, b.x);
            var x2 = Mathf.Min(a.x + a.width, b.x + b.width);
            var y1 = Mathf.Max(a.y, b.y);
            var y2 = Mathf.Min(a.y + a.height, b.y + b.height);

            if (x2 >= x1 && y2 >= y1)
            {
                return new RectInt(x1, y1, x2 - x1, y2 - y1);
            }

            return new RectInt();
        }

        /// <summary>
        /// Получение прямоугольника образованного объединением двух прямоугольников
        /// </summary>
        /// <param name="a">Первый прямоугольник</param>
        /// <param name="b">Второй прямоугольник</param>
        /// <returns>Прямоугольник полученный в результате объединения</returns>
        public static RectInt UnionRect(RectInt a, RectInt b)
        {
            var x1 = Mathf.Min(a.x, b.x);
            var x2 = Mathf.Max(a.x + a.width, b.x + b.width);
            var y1 = Mathf.Min(a.y, b.y);
            var y2 = Mathf.Max(a.y + a.height, b.y + b.height);

            return new RectInt(x1, y1, x2 - x1, y2 - y1);
        }

        /// <summary>
        /// Преобразование в объект прямоугольника из базового объекта
        /// </summary>
        /// <remarks>
        /// Метод анализирует реальный тип объекта и пробует соответственным образом выполнить преобразование
        /// </remarks>
        /// <param name="value">Значение</param>
        /// <returns>Прямоугольник</returns>
        public static RectInt ToRect(object value)
        {
            if (value is RectInt)
            {
                return ((RectInt)value);
            }
            else
            {
                if (value is string)
                {
                    return (DeserializeFromString((string)value));
                }
                else
                {
                    if (value is Rect rect)
                    {
                        return (new RectInt((int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height));
                    }
                }
            }

            return (new RectInt(0, 0, 0, 0));
        }
        #endregion
    }

    /// <summary>
    /// Статический класс для расширения функциональности типа RectOffset
    /// </summary>
    public static class XUnityRectOffset
    {
        #region Main methods
        /// <summary>
        /// Десереализация прямоугольника смещения из строки
        /// </summary>
        /// <param name="data">Строка данных</param>
        /// <returns>Прямоугольник смещения</returns>
        public static RectOffset DeserializeFromString(string data)
        {
            var rect = new RectOffset();
            var rectData = data.Split(';');
            rect.left = int.Parse(rectData[0]);
            rect.top = int.Parse(rectData[1]);
            rect.right = int.Parse(rectData[2]);
            rect.bottom = int.Parse(rectData[3]);
            return rect;
        }
        #endregion
    }
    /**@}*/
}
#endif
