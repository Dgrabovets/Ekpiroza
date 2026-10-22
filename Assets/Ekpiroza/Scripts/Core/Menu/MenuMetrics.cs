namespace Ekpiroza
{

/// <summary>
/// Поля и размеры букв для текущего листа
/// </summary>
public readonly struct MenuMetrics
{
    #region Constructors

    /// <summary>
    /// Создаёт числа рамы
    /// </summary>
    /// <param name="pad">Поле от края</param>
    /// <param name="titleSize">Размер заголовка</param>
    /// <param name="bodySize">Размер основного текста</param>
    /// <param name="stackColumns">Ставить указатель над текстом</param>
    public MenuMetrics(float pad, float titleSize, float bodySize, bool stackColumns)
    {
        Pad = pad;
        TitleSize = titleSize;
        BodySize = bodySize;
        StackColumns = stackColumns;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Поле от края
    /// </summary>
    public float Pad { get; }

    /// <summary>
    /// Размер заголовка
    /// </summary>
    public float TitleSize { get; }

    /// <summary>
    /// Размер основного текста
    /// </summary>
    public float BodySize { get; }

    /// <summary>
    /// Ставить указатель над текстом
    /// </summary>
    public bool StackColumns { get; }

    #endregion Properties
}
}
