namespace Ekpiroza
{

/// <summary>
/// Когда кнопку «Применить» можно нажать
/// </summary>
public static class DisplayGate
{
    #region Public Methods

    /// <summary>
    /// Кнопка доступна только без вопроса подтверждения и при новом черновике
    /// </summary>
    /// <param name="confirmVisible">На экране вопрос «оставить?»</param>
    /// <param name="sameDisplay">Черновик совпадает с записью</param>
    /// <returns>Истина, если применение разрешено</returns>
    public static bool AllowApply(bool confirmVisible, bool sameDisplay)
    {
        return !confirmVisible && !sameDisplay;
    }

    #endregion Public Methods
}
}
