using UnityEngine;

namespace Ekpiroza
{

/// <summary>
/// Считает раму от ширины, высоты и множителя текста
/// </summary>
public static class MenuLayout
{
    #region Constants

    /// <summary>
    /// Ниже этой ширины колонки становятся одна под другой
    /// </summary>
    public const float StackWidth = 900f;

    #endregion Constants

    #region Public Methods

    /// <summary>
    /// Считает поля и размеры букв
    /// </summary>
    /// <param name="width">Ширина листа</param>
    /// <param name="height">Высота листа</param>
    /// <param name="textScale">Множитель: 0.86, 1 или 1.18</param>
    /// <returns>Числа рамы</returns>
    public static MenuMetrics Measure(float width, float height, float textScale)
    {
        var pad = Mathf.Clamp(height * 0.045f, 16f, 64f);
        var titleSize = Mathf.Clamp(height * 0.062f * textScale, 32f, 84f);
        var bodySize = Mathf.Clamp(height * 0.024f * textScale, 14f, 28f);
        var stackColumns = width > 0f && width < StackWidth;
        return new MenuMetrics(pad, titleSize, bodySize, stackColumns);
    }

    #endregion Public Methods
}
}
