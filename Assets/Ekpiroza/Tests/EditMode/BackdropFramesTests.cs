using NUnit.Framework;

namespace Ekpiroza
{

/// <summary>
/// Решает, показывать ролик или запасную картинку
/// </summary>
public sealed class BackdropFramesTests
{
    #region Public Methods

    /// <summary>
    /// Первый пустой кадр ещё не повод прятать картинку
    /// </summary>
    [Test]
    public void StuckOpeningFrameKeepsTheStill()
    {
        Assert.IsFalse(BackdropFrames.ShowVideo(false, 0));
        Assert.IsFalse(BackdropFrames.ShowVideo(false, -1));
    }

    /// <summary>
    /// Идущий ролик сменяет картинку
    /// </summary>
    [Test]
    public void PlayingVideoReplacesTheStill()
    {
        Assert.IsTrue(BackdropFrames.ShowVideo(true, 0));
        Assert.IsTrue(BackdropFrames.ShowVideo(false, 12));
    }

    #endregion Public Methods
}
}
