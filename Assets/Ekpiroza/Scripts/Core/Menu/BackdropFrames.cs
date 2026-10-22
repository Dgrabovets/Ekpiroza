namespace Ekpiroza
{

/// <summary>
/// Выбирает ролик вместо запасной картинки
/// </summary>
public static class BackdropFrames
{
    #region Public Methods

    /// <summary>
    /// Ролик уже дал живые кадры
    /// </summary>
    /// <param name="isPlaying">Проигрыватель сообщает, что идёт воспроизведение</param>
    /// <param name="frame">Номер кадра, `-1` если кадра ещё нет</param>
    /// <returns>Истина, если лист должен показать текстуру ролика</returns>
    public static bool ShowVideo(bool isPlaying, long frame)
    {
        return isPlaying || frame > 0;
    }

    #endregion Public Methods
}
}
