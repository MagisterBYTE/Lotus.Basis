using System.Xml;

namespace Lotus.Maths
{
    /**
     * \defgroup MathSerialization Подсистема сериализации
     * \ingroup Math
     * \brief Подсистема сериализации обеспечивает сериализацию математических типов в распространены форматы данных.
     * @{
     */
    /// <summary>
    /// Статический класс реализующий методы расширения потоков чтения и записи XML данных для сериализации.
    /// математических типов в XML формат.
    /// </summary>
    /// <remarks>
    /// Для обеспечения большей гибкости и универсальности сериализация базовых классов и данных
    /// математической подсистемы в формате XML предусмотрена только в формате атрибутов элементов XML.
    /// </remarks>
    public static class XMathSerializationXml
    {
        #region Write methods
        /// <summary>
        /// Запись данных прямоугольника в формат атрибутов.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="rect">Прямоугольник.</param>
        public static void WriteRect2DToAttribute(this XmlWriter xmlWriter, string name, Rect2f rect)
        {
            xmlWriter.WriteStartAttribute(name);
            xmlWriter.WriteValue(rect.SerializeToString());
            xmlWriter.WriteEndAttribute();
        }

        /// <summary>
        /// Запись данных прямоугольника в формат атрибутов.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="rect">Прямоугольник.</param>
        public static void WriteRect2DToAttribute(this XmlWriter xmlWriter, string name, Rect2d rect)
        {
            xmlWriter.WriteStartAttribute(name);
            xmlWriter.WriteValue(rect.SerializeToString());
            xmlWriter.WriteEndAttribute();
        }

        /// <summary>
        /// Запись данных двухмерного вектора в формат атрибутов.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="vector">Двухмерный вектор.</param>
        public static void WriteVector2DToAttribute(this XmlWriter xmlWriter, string name, Vector2d vector)
        {
            xmlWriter.WriteStartAttribute(name);
            xmlWriter.WriteValue(vector.SerializeToString());
            xmlWriter.WriteEndAttribute();
        }

        /// <summary>
        /// Запись данных двухмерного вектора в формат атрибутов.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="vector">Двухмерный вектор.</param>
        public static void WriteVector2DToAttribute(this XmlWriter xmlWriter, string name, Vector2d vector)
        {
            xmlWriter.WriteStartAttribute(name);
            xmlWriter.WriteValue(vector.SerializeToString());
            xmlWriter.WriteEndAttribute();
        }

        /// <summary>
        /// Запись данных двухмерного вектора в формат атрибутов.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="vector">Двухмерный вектор.</param>
        public static void WriteVector2DToAttribute(this XmlWriter xmlWriter, string name, Vector2i vector)
        {
            xmlWriter.WriteStartAttribute(name);
            xmlWriter.WriteValue(vector.SerializeToString());
            xmlWriter.WriteEndAttribute();
        }

        /// <summary>
        /// Запись данных трехмерного вектора в формат атрибутов.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="vector">Двухмерный вектор.</param>
        public static void WriteVector3DToAttribute(this XmlWriter xmlWriter, string name, Vector3d vector)
        {
            xmlWriter.WriteStartAttribute(name);
            xmlWriter.WriteValue(vector.SerializeToString());
            xmlWriter.WriteEndAttribute();
        }

        /// <summary>
        /// Запись данных трехмерного вектора в формат атрибутов.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="vector">Двухмерный вектор.</param>
        public static void WriteVector3DToAttribute(this XmlWriter xmlWriter, string name, Vector3f vector)
        {
            xmlWriter.WriteStartAttribute(name);
            xmlWriter.WriteValue(vector.SerializeToString());
            xmlWriter.WriteEndAttribute();
        }
        #endregion

        #region Read methods 
        /// <summary>
        /// Чтение данных прямоугольника из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <returns>Прямоугольник.</returns>
        public static Rect2d ReadMathRect2DFromAttribute(this XmlReader xmlReader, string name)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Rect2d.DeserializeFromString(value);
            }
            return Rect2d.Empty;
        }

        /// <summary>
        /// Чтение данных прямоугольника из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случает отсутствия атрибута.</param>
        /// <returns>Прямоугольник.</returns>
        public static Rect2d ReadMathRect2DFromAttribute(this XmlReader xmlReader, string name, Rect2d defaultValue)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Rect2d.DeserializeFromString(value);
            }
            return defaultValue;
        }

        /// <summary>
        /// Чтение данных прямоугольника из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <returns>Прямоугольник.</returns>
        public static Rect2f ReadMathRect2DfFromAttribute(this XmlReader xmlReader, string name)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Rect2f.DeserializeFromString(value);
            }
            return Rect2f.Empty;
        }

        /// <summary>
        /// Чтение данных прямоугольника из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случает отсутствия атрибута.</param>
        /// <returns>Прямоугольник.</returns>
        public static Rect2f ReadMathRect2DfFromAttribute(this XmlReader xmlReader, string name, Rect2f defaultValue)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Rect2f.DeserializeFromString(value);
            }
            return defaultValue;
        }

        /// <summary>
        /// Чтение данных двухмерного вектора из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <returns>Двухмерный вектор.</returns>
        public static Vector2d ReadMathVector2DFromAttribute(this XmlReader xmlReader, string name)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Vector2d.DeserializeFromString(value);
            }
            return Vector2d.Zero;
        }

        /// <summary>
        /// Чтение данных двухмерного вектора из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случает отсутствия атрибута.</param>
        /// <returns>Двухмерный вектор.</returns>
        public static Vector2d ReadMathVector2DFromAttribute(this XmlReader xmlReader, string name, Vector2d defaultValue)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Vector2d.DeserializeFromString(value);
            }
            return defaultValue;
        }

        /// <summary>
        /// Чтение данных двухмерного вектора из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <returns>Двухмерный вектор.</returns>
        public static Vector2d ReadMathVector2DfFromAttribute(this XmlReader xmlReader, string name)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Vector2d.DeserializeFromString(value);
            }
            return Vector2d.Zero;
        }

        /// <summary>
        /// Чтение данных двухмерного вектора из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случает отсутствия атрибута.</param>
        /// <returns>Двухмерный вектор.</returns>
        public static Vector2d ReadMathVector2DfFromAttribute(this XmlReader xmlReader, string name, Vector2d defaultValue)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Vector2d.DeserializeFromString(value);
            }
            return defaultValue;
        }

        /// <summary>
        /// Чтение данных двухмерного вектора из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <returns>Двухмерный вектор.</returns>
        public static Vector2i ReadMathVector2DiFromAttribute(this XmlReader xmlReader, string name)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Vector2i.DeserializeFromString(value);
            }
            return Vector2i.Zero;
        }

        /// <summary>
        /// Чтение данных двухмерного вектора из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случает отсутствия атрибута.</param>
        /// <returns>Двухмерный вектор.</returns>
        public static Vector2i ReadMathVector2DiFromAttribute(this XmlReader xmlReader, string name, Vector2i defaultValue)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Vector2i.DeserializeFromString(value);
            }
            return defaultValue;
        }

        /// <summary>
        /// Чтение данных трехмерного вектора из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <returns>Трехмерный вектор.</returns>
        public static Vector3d ReadMathVector3DFromAttribute(this XmlReader xmlReader, string name)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Vector3d.DeserializeFromString(value);
            }
            return Vector3d.Zero;
        }

        /// <summary>
        /// Чтение данных трехмерного вектора из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случает отсутствия атрибута.</param>
        /// <returns>Трехмерный вектор.</returns>
        public static Vector3d ReadMathVector3DFromAttribute(this XmlReader xmlReader, string name, Vector3d defaultValue)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Vector3d.DeserializeFromString(value);
            }
            return defaultValue;
        }

        /// <summary>
        /// Чтение данных трехмерного вектора из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <returns>Трехмерный вектор.</returns>
        public static Vector3f ReadMathVector3DfFromAttribute(this XmlReader xmlReader, string name)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Vector3f.DeserializeFromString(value);
            }
            return Vector3f.Zero;
        }

        /// <summary>
        /// Чтение данных трехмерного вектора из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случает отсутствия атрибута.</param>
        /// <returns>Трехмерный вектор.</returns>
        public static Vector3f ReadMathVector3DfFromAttribute(this XmlReader xmlReader, string name, Vector3f defaultValue)
        {
            string? value;
            if ((value = xmlReader.GetAttribute(name)) != null)
            {
                return Vector3f.DeserializeFromString(value);
            }
            return defaultValue;
        }
        #endregion
    }
    /**@}*/
}