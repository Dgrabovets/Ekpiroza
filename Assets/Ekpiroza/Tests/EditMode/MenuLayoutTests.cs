using NUnit.Framework;

namespace Ekpiroza
{

/// <summary>
/// Проверяет числа рамы на широком и узком окне
/// </summary>
public sealed class MenuLayoutTests
{
    #region Public Methods

    /// <summary>
    /// На широком листе колонки рядом, заголовок внутри 32–84
    /// </summary>
    [Test]
    public void WideSheetKeepsColumnsSideBySide()
    {
        var metrics = MenuLayout.Measure(1600f, 900f, 1f);

        Assert.IsFalse(metrics.StackColumns);
        Assert.GreaterOrEqual(metrics.TitleSize, 32f);
        Assert.LessOrEqual(metrics.TitleSize, 84f);
        Assert.GreaterOrEqual(metrics.Pad, 16f);
        Assert.LessOrEqual(metrics.Pad, 64f);
    }

    /// <summary>
    /// Ниже 900 по ширине указатель уходит над текстом
    /// </summary>
    [Test]
    public void NarrowSheetStacksColumns()
    {
        var metrics = MenuLayout.Measure(800f, 700f, 1f);

        Assert.IsTrue(metrics.StackColumns);
    }

    /// <summary>
    /// Крупный текст увеличивает заголовок, но не выходит за потолок
    /// </summary>
    [Test]
    public void LargeTextScaleRaisesTitleUntilCap()
    {
        var normal = MenuLayout.Measure(1600f, 900f, 1f);
        var large = MenuLayout.Measure(1600f, 900f, 1.18f);

        Assert.Greater(large.TitleSize, normal.TitleSize);
        Assert.LessOrEqual(large.TitleSize, 84f);
    }

    #endregion Public Methods
}
}
