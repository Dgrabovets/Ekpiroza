namespace Ekpiroza
{

/// <summary>
/// Абзац и сноски главного меню
/// </summary>
public static class MainMenuCopy
{
    #region Constants

    /// <summary>
    /// Абзац справа
    /// </summary>
    public const string Paragraph = "Диалоговая ролевая игра об одном полисе. Война приходит сама. В этих сценах можно прочитать, о чём игра, кто её собирает, и настроить экран, звук и размер текста.";

    #endregion Constants

    #region Public Methods

    /// <summary>
    /// Короткие сноски по кругу
    /// </summary>
    /// <returns>Фразы сносок</returns>
    public static string[] Notes()
    {
        return new[]
        {
            "Кнопка «Играть» пока только репетирует.",
            "Настройки уже настоящие. Город ещё за дверью.",
            "Если буквы стали крупнее, это не осада. Это ползунок.",
            "Рамка подстраивается под окно. Город подстраивается позже."
        };
    }

    #endregion Public Methods
}
}
