using UnityEngine;

namespace Lotus.Core.Components
{
    /// <summary>
    /// Интерфейс для проверки поиска интерфейсов на компонентах.
    /// </summary>
    public interface ILotusTestBehaviour
    {
    }

    /// <summary>
    /// Пустой компонент для запуска корутин и проверки расширений <see cref="MonoBehaviour"/>.
    /// </summary>
    public class LotusTestBehaviour : MonoBehaviour, ILotusTestBehaviour
    {
    }
}
