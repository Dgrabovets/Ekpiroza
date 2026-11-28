namespace System.Runtime.CompilerServices
{
    /// <summary>
    /// Нужен компилятору для записей и выражений with, а в .NET Standard 2.1 его нет
    /// </summary>
    internal static class IsExternalInit
    {
    }
}
