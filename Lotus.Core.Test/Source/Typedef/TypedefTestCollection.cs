namespace Lotus.Core.Typedef
{
    /// <summary>
    /// Общая коллекция тестов Typedef: глобальный локализатор нельзя менять параллельно.
    /// </summary>
    [CollectionDefinition("Typedef", DisableParallelization = true)]
    public class TypedefTestCollection
    {
    }
}
