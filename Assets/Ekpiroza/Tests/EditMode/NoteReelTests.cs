using NUnit.Framework;

namespace Ekpiroza
{

/// <summary>
/// Проверяет круг коротких сносок
/// </summary>
public sealed class NoteReelTests
{
    #region Public Methods

    /// <summary>
    /// После последней фразы круг начинается сначала
    /// </summary>
    [Test]
    public void NextWrapsToTheFirstLine()
    {
        Assert.AreEqual(1, NoteReel.Next(0, 3));
        Assert.AreEqual(0, NoteReel.Next(2, 3));
    }

    /// <summary>
    /// Одна фраза не переключается
    /// </summary>
    [Test]
    public void SingleLineStaysPut()
    {
        Assert.AreEqual(0, NoteReel.Next(0, 1));
    }

    #endregion Public Methods
}
}
