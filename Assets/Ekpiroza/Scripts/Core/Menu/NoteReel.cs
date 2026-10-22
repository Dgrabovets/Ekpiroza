namespace Ekpiroza
{

/// <summary>
/// Индекс сноски, которая сменяется по кругу
/// </summary>
public static class NoteReel
{
    #region Public Methods

    /// <summary>
    /// Следующий индекс
    /// </summary>
    /// <param name="index">Текущий индекс</param>
    /// <param name="count">Сколько фраз</param>
    /// <returns>Следующий индекс или 0, если фраза одна</returns>
    public static int Next(int index, int count)
    {
        if (count <= 1)
            return 0;

        return (index + 1) % count;
    }

    #endregion Public Methods
}
}
