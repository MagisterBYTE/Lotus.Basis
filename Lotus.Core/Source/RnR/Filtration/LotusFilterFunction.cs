namespace Lotus.Core
{
    /** \addtogroup CoreRequestAndResponse
	*@{*/
    /// <summary>
    /// Функции для фильтрации данных.
    /// </summary>
    public enum TFilterFunction
    {
        /// <summary>
        /// Равно аргументу.
        /// </summary>
        Equals = 0,

        /// <summary>
        /// Не равно аргументу.
        /// </summary>
        NotEqual = 1,

        /// <summary>
        /// Меньше аргумента.
        /// </summary>
        LessThan = 2,

        /// <summary>
        /// Меньше или равно аргументу.
        /// </summary>
        LessThanOrEqual = 3,

        /// <summary>
        /// Больше аргумента.
        /// </summary>
        GreaterThan = 4,

        /// <summary>
        /// Больше или равно аргументу.
        /// </summary>
        GreaterThanOrEqual = 5,

        /// <summary>
        /// Между первым аргументом (меньшим) и вторым аргументом (большим).
        /// </summary>
        Between = 6,

        /// <summary>
        /// Аргумент (строка) может находиться в любом месте с учётом регистра.
        /// Аргумент (иной): значение должно присутствовать в аргументе массива.
        /// </summary>
        Contains = 7,

        /// <summary>
        /// Аргумент (строка) должен находиться в начале с учётом регистра.
        /// </summary>
        StartsWith = 8,

        /// <summary>
        /// Аргумент (строка) должен находиться в конце с учётом регистра.
        /// </summary>
        EndsWith = 9,

        /// <summary>
        /// Аргумент (строка) должен сравниваться с учётом оператора Like.
        /// </summary>
        Like = 10,

        /// <summary>
        /// Не равно пустой или NULL строке. Аргумент НЕ требуется.
        /// Не равно значению NULL для иных объектов.
        /// </summary>
        NotEmpty = 11,

        /// <summary>
        /// Равно пустой или NULL строке. Аргумент НЕ требуется.
        /// Равно значению NULL для иных объектов.
        /// </summary>
        Empty = 12,

        /// <summary>
        /// Любой из проверяемых элементов списка должен находиться в массиве аргумента.
        /// </summary>
        /// <remarks>
        /// filter [1, 2].
        /// item01 [1,2,3] -&gt; true.
        /// item02 [4,2,3] -&gt; true.
        /// item03 [2,3]   -&gt; true.
        /// item04 [1,2]   -&gt; true.
        /// item05 [4,5]   -&gt; false.
        /// </remarks>
        IncludeAny = 13,

        /// <summary>
        /// Все проверяемые элементы списка должны находиться в массиве аргумента.
        /// </summary>
        /// <remarks>
        /// filter [1, 2].
        /// item01 [1,2,3] -&gt; true.
        /// item02 [4,2,3] -&gt; false.
        /// item03 [2,3]   -&gt; false.
        /// item04 [1,2]   -&gt; true.
        /// item05 [4,5]   -&gt; false.
        /// </remarks>
        IncludeAll = 14,

        /// <summary>
        /// Проверяемые элементы списка должны быть равны массиву аргумента.
        /// </summary>
        /// <remarks>
        /// filter [1, 2].
        /// item01 [1,2,3] -&gt; false.
        /// item02 [4,2,3] -&gt; false.
        /// item03 [2,3]   -&gt; false.
        /// item04 [1,2]   -&gt; true.
        /// item05 [4,5]   -&gt; false.
        /// </remarks>
        IncludeEquals = 15,

        /// <summary>
        /// Ни один из проверяемых элементов списка не должен находиться в массиве аргумента.
        /// </summary>
        /// <remarks>
        /// filter [1, 2].
        /// item01 [1,2,3] -&gt; false.
        /// item02 [4,2,3] -&gt; false.
        /// item03 [2,3]   -&gt; false.
        /// item04 [1,2]   -&gt; false.
        /// item05 [4,5]   -&gt; true.
        /// </remarks>
        IncludeNone = 16,
    }
    /**@}*/
}