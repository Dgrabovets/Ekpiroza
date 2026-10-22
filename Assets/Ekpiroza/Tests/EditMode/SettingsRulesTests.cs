using NUnit.Framework;

namespace Ekpiroza
{

/// <summary>
/// Проверяет правила громкости и кнопки «Применить»
/// </summary>
public sealed class SettingsRulesTests
{
    #region Public Methods

    /// <summary>
    /// Громкость не выходит из нуля и единицы
    /// </summary>
    [Test]
    public void VolumeStaysInsideZeroAndOne()
    {
        Assert.AreEqual(0f, AudioLevels.Clamp(-1f));
        Assert.AreEqual(1f, AudioLevels.Clamp(2f));
        Assert.AreEqual(0.4f, AudioLevels.Bus(0.4f));
        Assert.AreEqual(0.7f, AudioLevels.Listener(0.7f));
    }

    /// <summary>
    /// «Применить» молчит, пока режим тот же или ждётся ответ
    /// </summary>
    [Test]
    public void ApplyStaysOffUntilTheDisplayDraftChanges()
    {
        Assert.IsFalse(DisplayGate.AllowApply(false, true));
        Assert.IsFalse(DisplayGate.AllowApply(true, false));
        Assert.IsTrue(DisplayGate.AllowApply(false, false));
    }

    #endregion Public Methods
}
}
