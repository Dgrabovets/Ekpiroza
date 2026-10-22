namespace Ekpiroza
{

/// <summary>
/// Сохранённые настройки игры
/// </summary>
public sealed class GameSettings
{
    /// <summary>
    /// Создаёт набор настроек
    /// </summary>
    /// <param name="displayMode">Режим окна</param>
    /// <param name="width">Ширина в пикселях</param>
    /// <param name="height">Высота в пикселях</param>
    /// <param name="vSync">Включена ли вертикальная синхронизация</param>
    /// <param name="master">Общая громкость от 0 до 1</param>
    /// <param name="music">Громкость музыки от 0 до 1</param>
    /// <param name="effects">Громкость эффектов от 0 до 1</param>
    /// <param name="textScale">Размер текста: 0 мелкий, 1 обычный, 2 крупный</param>
    public GameSettings(
        DisplayModeKind displayMode,
        int width,
        int height,
        bool vSync,
        float master,
        float music,
        float effects,
        int textScale)
    {
        DisplayMode = displayMode;
        Width = width;
        Height = height;
        VSync = vSync;
        Master = master;
        Music = music;
        Effects = effects;
        TextScale = textScale;
    }

    /// <summary>
    /// Режим окна
    /// </summary>
    public DisplayModeKind DisplayMode { get; }

    /// <summary>
    /// Ширина в пикселях
    /// </summary>
    public int Width { get; }

    /// <summary>
    /// Высота в пикселях
    /// </summary>
    public int Height { get; }

    /// <summary>
    /// Включена ли вертикальная синхронизация
    /// </summary>
    public bool VSync { get; }

    /// <summary>
    /// Общая громкость от 0 до 1
    /// </summary>
    public float Master { get; }

    /// <summary>
    /// Громкость музыки от 0 до 1
    /// </summary>
    public float Music { get; }

    /// <summary>
    /// Громкость эффектов от 0 до 1
    /// </summary>
    public float Effects { get; }

    /// <summary>
    /// Размер текста: 0 мелкий, 1 обычный, 2 крупный
    /// </summary>
    public int TextScale { get; }

    /// <summary>
    /// Настройки первого запуска
    /// </summary>
    /// <returns>Окно без рамки, 1920×1080, синхронизация включена, обычный текст</returns>
    public static GameSettings CreateDefault()
    {
        return new GameSettings(
            DisplayModeKind.Borderless,
            1920,
            1080,
            true,
            1f,
            0.8f,
            0.8f,
            1);
    }
}
}
