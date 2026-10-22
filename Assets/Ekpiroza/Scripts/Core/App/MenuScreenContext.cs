namespace Ekpiroza
{

/// <summary>
/// Какой экран открыт в текущей сцене
/// </summary>
public sealed class MenuScreenContext
{
    /// <summary>
    /// Создаёт контекст экрана
    /// </summary>
    /// <param name="screen">Экран этой сцены</param>
    public MenuScreenContext(MenuScreen screen)
    {
        Screen = screen;
    }

    /// <summary>
    /// Экран этой сцены
    /// </summary>
    public MenuScreen Screen { get; }
}
}
