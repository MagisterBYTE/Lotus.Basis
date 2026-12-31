#if UNITY_2017_1_OR_NEWER
using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityExtension
    *@{*/
    /// <summary>
    /// Статический класс реализующий методы расширения для типа <see cref="UnityEngine.Rect"/>
    /// </summary>
    public static class XUnityRectExtension
    {
        #region Main methods
        /// <summary>
        /// Сериализация прямоугольника в строку
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <returns>Строка данных</returns>
        public static string SerializeToString(this Rect @this)
        {
            return XStructConverter.Format(@this.x, @this.y, @this.width, @this.height);
        }

        /// <summary>
        /// Получение прямоугольника полученного в результате пересечения
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="rectOther">Прямоугольник</param>
        /// <returns>Прямоугольник полученный в результате пересечения</returns>
        public static Rect Intersect(this Rect @this, Rect rectOther)
        {
            return XUnityRect.IntersectRect(rectOther, @this);
        }

        /// <summary>
        /// Получение прямоугольника полученного в результате объединения
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="rectOther">Прямоугольник</param>
        /// <returns>Прямоугольник полученный в результате объединения</returns>
        public static Rect Union(this Rect @this, Rect rectOther)
        {
            return XUnityRect.UnionRect(rectOther, @this);
        }

        /// <summary>
        /// Увеличение/уменьшение размеров прямоугольника из центра на указанные величины
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="width">Ширина</param>
        /// <param name="height">Высота</param>
        /// <returns>Прямоугольник полученный в результате увеличения/уменьшения</returns>
        public static Rect Inflate(this Rect @this, float width, float height)
        {
            return new Rect(@this.x - width, @this.y - height, @this.width + (2 * width), @this.height + (2 * height));
        }

        /// <summary>
        /// Деление прямоугольника на указанное количество столбцов и возвращение прямоугольника столбца по индексу
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="columnCount">Количество столбцов</param>
        /// <param name="columnIndex">Индекс столбца</param>
        /// <returns>Прямоугольник столбца по индексу</returns>
        public static Rect GetColumnFromIndex(this Rect @this, int columnCount, int columnIndex)
        {
            var rect = new Rect(@this.x + (columnIndex * @this.width / columnCount),
                @this.y, @this.width / columnCount, @this.height);

            return rect;
        }

        /// <summary>
        /// Деление прямоугольника на указанное количество столбцов
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="percentOne">Процент ширины первого прямоугольника</param>
        /// <param name="rectOne">Прямоугольник для сохранения результата</param>
        /// <param name="percentTwo">Процент ширины второго прямоугольника</param>
        /// <param name="rectTwo">Прямоугольник для сохранения результата</param>
        /// <param name="offsetFromLeft">Дополнительное абсолютное смещение слева</param>
        /// <param name="offsetFromRight">Дополнительное абсолютное смещение справа</param>
        public static void GetColumns(this Rect @this, float percentOne, ref Rect rectOne,
            float percentTwo, ref Rect rectTwo, float offsetFromLeft, float offsetFromRight)
        {
            @this.GetColumnsWithOffset(percentOne, ref rectOne, percentTwo, ref rectTwo, offsetFromLeft, offsetFromRight);
        }

        /// <summary>
        /// Деление прямоугольника на указанное количество столбцов со смещением
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="percentOne">Процент ширины первого прямоугольника</param>
        /// <param name="rectOne">Прямоугольник для сохранения результата</param>
        /// <param name="percentTwo">Процент ширины второго прямоугольника</param>
        /// <param name="rectTwo">Прямоугольник для сохранения результата</param>
        /// <param name="offsetFromLeft">Дополнительное абсолютное смещение слева</param>
        /// <param name="offsetFromRight">Дополнительное абсолютное смещение справа</param>
        public static void GetColumnsWithOffset(this Rect @this, float percentOne, ref Rect rectOne,
            float percentTwo, ref Rect rectTwo, float offsetFromLeft, float offsetFromRight)
        {
            var width = @this.width - (offsetFromLeft + offsetFromRight);

            rectOne.x = @this.x + offsetFromLeft;
            rectOne.y = @this.y;
            rectOne.width = width * percentOne;
            rectOne.height = @this.height;

            rectTwo.x = rectOne.xMax;
            rectTwo.y = @this.y;
            rectTwo.width = width * percentTwo;
            rectTwo.height = @this.height;
        }

        /// <summary>
        /// Деление прямоугольника на указанное количество столбцов со смещением справа
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="percentOne">Процент ширины первого прямоугольника</param>
        /// <param name="rectOne">Прямоугольник для сохранения результата</param>
        /// <param name="percentTwo">Процент ширины второго прямоугольника</param>
        /// <param name="rectTwo">Прямоугольник для сохранения результата</param>
        /// <param name="offsetFromRight">Дополнительное абсолютное смещение справа</param>
        public static void GetColumnsWithOffsetRight(this Rect @this, float percentOne, ref Rect rectOne,
            float percentTwo, ref Rect rectTwo, float offsetFromRight)
        {
            var width = @this.width - (offsetFromRight);

            rectOne.x = @this.x;
            rectOne.y = @this.y;
            rectOne.width = width * percentOne;
            rectOne.height = @this.height;

            rectTwo.x = rectOne.xMax;
            rectTwo.y = @this.y;
            rectTwo.width = width * percentTwo;
            rectTwo.height = @this.height;
        }

        /// <summary>
        /// Деление прямоугольника на указанное количество столбцов со смещением слева
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="percentOne">Процент ширины первого прямоугольника</param>
        /// <param name="rectOne">Прямоугольник для сохранения результата</param>
        /// <param name="percentTwo">Процент ширины второго прямоугольника</param>
        /// <param name="rectTwo">Прямоугольник для сохранения результата</param>
        /// <param name="offsetFromLeft">Дополнительное абсолютное смещение слева</param>
        public static void GetColumnsWithOffsetLeft(this Rect @this, float percentOne, ref Rect rectOne,
            float percentTwo, ref Rect rectTwo, float offsetFromLeft)
        {
            var width = @this.width - (offsetFromLeft);

            rectOne.x = @this.x + offsetFromLeft;
            rectOne.y = @this.y;
            rectOne.width = width * percentOne;
            rectOne.height = @this.height;

            rectTwo.x = rectOne.xMax;
            rectTwo.y = @this.y;
            rectTwo.width = width * percentTwo;
            rectTwo.height = @this.height;
        }

        /// <summary>
        /// Деление прямоугольника на указанное количество строк и возвращение прямоугольника строки по индексу
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="rowCount">Количество строк</param>
        /// <param name="rowIndex">Индекс строки</param>
        /// <returns>Прямоугольник строки по индексу</returns>
        public static Rect GetRowFromIndex(this Rect @this, int rowCount, int rowIndex)
        {
            var rect = new Rect(@this.x, @this.y + (rowIndex * @this.height / rowCount),
                @this.width, @this.height / rowCount);

            return rect;
        }

        /// <summary>
        /// Получение прямоугольника смещенного по вертикали и горизонтали
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="offsetX">Смещение по горизонтали</param>
        /// <param name="offsetY">Смещение по вертикали</param>
        /// <returns>Прямоугольник полученный в результате смещения</returns>
        public static Rect GetFromOffset(this Rect @this, float offsetX, float offsetY)
        {
            return new Rect(@this.x + offsetX, @this.y + offsetY, @this.width, @this.height);
        }

        /// <summary>
        /// Получение прямоугольника смещенного по вертикали
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="offsetY">Смещение по вертикали</param>
        /// <returns>Прямоугольник полученный в результате смещения</returns>
        public static Rect GetFromOffsetY(this Rect @this, float offsetY)
        {
            return new Rect(@this.x, @this.y + offsetY, @this.width, @this.height);
        }

        /// <summary>
        /// Получение прямоугольника смещенного по горизонтали
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="offsetX">Смещение по горизонтали</param>
        /// <returns>Прямоугольник полученный в результате смещения</returns>
        public static Rect GetFromOffsetX(this Rect @this, float offsetX)
        {
            return new Rect(@this.x + offsetX, @this.y, @this.width, @this.height);
        }
        #endregion
    }

    /// <summary>
    /// Статический класс реализующий методы расширения для типа <see cref="UnityEngine.RectInt"/>
    /// </summary>
    public static class XUnityRectIntExtension
    {
        #region Main methods
        /// <summary>
        /// Сериализация прямоугольника в строку
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <returns>Строка данных</returns>
        public static string SerializeToString(this RectInt @this)
        {
            return XStructConverter.Format(@this.x, @this.y, @this.width, @this.height);
        }

        /// <summary>
        /// Получение прямоугольника полученного в результате пересечения
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="rectOther">Прямоугольник</param>
        /// <returns>Прямоугольник полученный в результате пересечения</returns>
        public static RectInt Intersect(this RectInt @this, RectInt rectOther)
        {
            return XUnityRectInt.IntersectRect(rectOther, @this);
        }

        /// <summary>
        /// Получение прямоугольника полученного в результате объединения
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="rectOther">Прямоугольник</param>
        /// <returns>Прямоугольник полученный в результате объединения</returns>
        public static RectInt Union(this RectInt @this, RectInt rectOther)
        {
            return XUnityRectInt.UnionRect(rectOther, @this);
        }

        /// <summary>
        /// Увеличение/уменьшение размеров прямоугольника из центра на указанные величины
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="width">Ширина</param>
        /// <param name="height">Высота</param>
        /// <returns>Прямоугольник полученный в результате увеличения/уменьшения</returns>
        public static RectInt Inflate(this RectInt @this, int width, int height)
        {
            return new RectInt(@this.x - width, @this.y - height, @this.width + (2 * width), @this.height + (2 * height));
        }

        /// <summary>
        /// Деление прямоугольника на указанное количество столбцов и возвращение прямоугольника столбца по индексу
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="columnCount">Количество столбцов</param>
        /// <param name="columnIndex">Индекс столбца</param>
        /// <returns>Прямоугольник столбца по индексу</returns>
        public static RectInt GetColumnFromIndex(this RectInt @this, int columnCount, int columnIndex)
        {
            var rect = new RectInt(@this.x + (columnIndex * @this.width / columnCount),
                @this.y, @this.width / columnCount, @this.height);

            return rect;
        }

        /// <summary>
        /// Деление прямоугольника на указанное количество столбцов
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="percentOne">Процент ширины первого прямоугольника</param>
        /// <param name="rectOne">Прямоугольник для сохранения результата</param>
        /// <param name="percentTwo">Процент ширины второго прямоугольника</param>
        /// <param name="rectTwo">Прямоугольник для сохранения результата</param>
        /// <param name="offsetFromLeft">Дополнительное абсолютное смещение слева</param>
        /// <param name="offsetFromRight">Дополнительное абсолютное смещение справа</param>
        public static void GetColumns(this RectInt @this, float percentOne, ref RectInt rectOne,
            float percentTwo, ref RectInt rectTwo, int offsetFromLeft, int offsetFromRight)
        {
            @this.GetColumnsWithOffset(percentOne, ref rectOne, percentTwo, ref rectTwo, offsetFromLeft, offsetFromRight);
        }

        /// <summary>
        /// Деление прямоугольника на указанное количество столбцов со смещением
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="percentOne">Процент ширины первого прямоугольника</param>
        /// <param name="rectOne">Прямоугольник для сохранения результата</param>
        /// <param name="percentTwo">Процент ширины второго прямоугольника</param>
        /// <param name="rectTwo">Прямоугольник для сохранения результата</param>
        /// <param name="offsetFromLeft">Дополнительное абсолютное смещение слева</param>
        /// <param name="offsetFromRight">Дополнительное абсолютное смещение справа</param>
        public static void GetColumnsWithOffset(this RectInt @this, float percentOne, ref RectInt rectOne,
            float percentTwo, ref RectInt rectTwo, int offsetFromLeft, int offsetFromRight)
        {
            var width = @this.width - (offsetFromLeft + offsetFromRight);

            rectOne.x = @this.x + offsetFromLeft;
            rectOne.y = @this.y;
            rectOne.width = Mathf.RoundToInt(width * percentOne);
            rectOne.height = @this.height;

            rectTwo.x = rectOne.xMax;
            rectTwo.y = @this.y;
            rectTwo.width = Mathf.RoundToInt(width * percentTwo);
            rectTwo.height = @this.height;
        }

        /// <summary>
        /// Деление прямоугольника на указанное количество столбцов со смещением справа
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="percentOne">Процент ширины первого прямоугольника</param>
        /// <param name="rectOne">Прямоугольник для сохранения результата</param>
        /// <param name="percentTwo">Процент ширины второго прямоугольника</param>
        /// <param name="rectTwo">Прямоугольник для сохранения результата</param>
        /// <param name="offsetFromRight">Дополнительное абсолютное смещение справа</param>
        public static void GetColumnsWithOffsetRight(this RectInt @this, float percentOne, ref RectInt rectOne,
            float percentTwo, ref RectInt rectTwo, int offsetFromRight)
        {
            var width = @this.width - (offsetFromRight);

            rectOne.x = @this.x;
            rectOne.y = @this.y;
            rectOne.width = Mathf.RoundToInt(width * percentOne);
            rectOne.height = @this.height;

            rectTwo.x = rectOne.xMax;
            rectTwo.y = @this.y;
            rectTwo.width = Mathf.RoundToInt(width * percentTwo);
            rectTwo.height = @this.height;
        }

        /// <summary>
        /// Деление прямоугольника на указанное количество столбцов со смещением слева
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="percentOne">Процент ширины первого прямоугольника</param>
        /// <param name="rectOne">Прямоугольник для сохранения результата</param>
        /// <param name="percentTwo">Процент ширины второго прямоугольника</param>
        /// <param name="rectTwo">Прямоугольник для сохранения результата</param>
        /// <param name="offsetFromLeft">Дополнительное абсолютное смещение слева</param>
        public static void GetColumnsWithOffsetLeft(this RectInt @this, float percentOne, ref RectInt rectOne,
            float percentTwo, ref RectInt rectTwo, int offsetFromLeft)
        {
            var width = @this.width - (offsetFromLeft);

            rectOne.x = @this.x + offsetFromLeft;
            rectOne.y = @this.y;
            rectOne.width = Mathf.RoundToInt(width * percentOne);
            rectOne.height = @this.height;

            rectTwo.x = rectOne.xMax;
            rectTwo.y = @this.y;
            rectTwo.width = Mathf.RoundToInt(width * percentTwo);
            rectTwo.height = @this.height;
        }

        /// <summary>
        /// Деление прямоугольника на указанное количество строк и возвращение прямоугольника строки по индексу
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="rowCount">Количество строк</param>
        /// <param name="rowIndex">Индекс строки</param>
        /// <returns>Прямоугольник строки по индексу</returns>
        public static RectInt GetRowFromIndex(this RectInt @this, int rowCount, int rowIndex)
        {
            var rect = new RectInt(@this.x, @this.y + (rowIndex * @this.height / rowCount),
                @this.width, @this.height / rowCount);

            return rect;
        }

        /// <summary>
        /// Получение прямоугольника смещенного по вертикали и горизонтали
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="offsetX">Смещение по горизонтали</param>
        /// <param name="offsetY">Смещение по вертикали</param>
        /// <returns>Прямоугольник полученный в результате смещения</returns>
        public static RectInt GetFromOffset(this RectInt @this, int offsetX, int offsetY)
        {
            return new RectInt(@this.x + offsetX, @this.y + offsetY, @this.width, @this.height);
        }

        /// <summary>
        /// Получение прямоугольника смещенного по вертикали
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="offsetY">Смещение по вертикали</param>
        /// <returns>Прямоугольник полученный в результате смещения</returns>
        public static RectInt GetFromOffsetY(this RectInt @this, int offsetY)
        {
            return new RectInt(@this.x, @this.y + offsetY, @this.width, @this.height);
        }

        /// <summary>
        /// Получение прямоугольника смещенного по горизонтали
        /// </summary>
        /// <param name="this">Прямоугольник</param>
        /// <param name="offsetX">Смещение по горизонтали</param>
        /// <returns>Прямоугольник полученный в результате смещения</returns>
        public static RectInt GetFromOffsetX(this RectInt @this, int offsetX)
        {
            return new RectInt(@this.x + offsetX, @this.y, @this.width, @this.height);
        }
        #endregion
    }

    /// <summary>
    /// Статический класс реализующий методы расширения для типа <see cref="UnityEngine.RectOffset"/>
    /// </summary>
    public static class XUnityRectOffsetExtension
    {
        #region Main methods
        /// <summary>
        /// Сериализация прямоугольника смещения в строку
        /// </summary>
        /// <param name="this">Прямоугольник смещения</param>
        /// <returns>Строка данных</returns>
        public static string SerializeToString(this RectOffset @this)
        {
            return XStructConverter.Format(@this.left, @this.top, @this.right, @this.bottom);
        }

        /// <summary>
        /// Установка границ по границам спрайта
        /// </summary>
        /// <param name="this">Прямоугольник смещения</param>
        /// <param name="border">Границы спрайта</param>
        public static void SetFromBorderSprite(this RectOffset @this, Vector4 border)
        {
            @this.left = (int)border.x;
            @this.top = (int)border.w;
            @this.right = (int)border.z;
            @this.bottom = (int)border.y;
        }

        /// <summary>
        /// Конвертация в стандартную форму границ спрайта
        /// </summary>
        /// <param name="this">Прямоугольник смещения</param>
        /// <returns>Границы спрайта</returns>
        public static Vector4 ToBorderSprite(this RectOffset @this)
        {
            var border = new Vector4(@this.left, @this.bottom, @this.right, @this.top);
            return (border);
        }

        /// <summary>
        /// Конвертация в стандартную форму границ
        /// </summary>
        /// <param name="this">Прямоугольник смещения</param>
        /// <returns>Границы</returns>
        public static Vector4 ToBorderDefault(this RectOffset @this)
        {
            var border = new Vector4(@this.left, @this.top, @this.right, @this.bottom);
            return (border);
        }
        #endregion
    }
    /**@}*/
}
#endif
