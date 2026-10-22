using UnityEngine;

namespace Ekpiroza
{

/// <summary>
/// Настройки в PlayerPrefs и применение их к экрану и громкости
/// </summary>
public sealed class GameSettingsService : IGameSettingsService
{
    #region Constants

    /// <summary>
    /// Ключ режима окна
    /// </summary>
    const string DisplayModeKey = "ekpiroza.displayMode";

    /// <summary>
    /// Ключ ширины
    /// </summary>
    const string WidthKey = "ekpiroza.width";

    /// <summary>
    /// Ключ высоты
    /// </summary>
    const string HeightKey = "ekpiroza.height";

    /// <summary>
    /// Ключ вертикальной синхронизации
    /// </summary>
    const string VSyncKey = "ekpiroza.vSync";

    /// <summary>
    /// Ключ общей громкости
    /// </summary>
    const string MasterKey = "ekpiroza.master";

    /// <summary>
    /// Ключ громкости музыки
    /// </summary>
    const string MusicKey = "ekpiroza.music";

    /// <summary>
    /// Ключ громкости эффектов
    /// </summary>
    const string EffectsKey = "ekpiroza.effects";

    /// <summary>
    /// Ключ размера текста
    /// </summary>
    const string TextScaleKey = "ekpiroza.textScale";

    /// <summary>
    /// Ключ признака, что режим окна уже сохраняли
    /// </summary>
    const string SavedKey = "ekpiroza.settingsSaved";

    #endregion Constants

    #region Fields

    /// <summary>
    /// Режим окна уже восстановлен в этом запуске редактора или игрока
    /// </summary>
    static bool _displayRestored;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Читает настройки и ставит громкость. Режим окна восстанавливает один раз, если его уже сохраняли
    /// </summary>
    public GameSettingsService()
    {
        Current = Load();
        MenuBackdrop.Instance?.ApplyVolumes(Current.Master, Current.Music, Current.Effects);
        if (_displayRestored)
            return;

        _displayRestored = true;
        if (PlayerPrefs.GetInt(SavedKey, 0) == 0)
            return;

        ApplyDisplay(Current);
    }

    #endregion Constructors

    #region Properties

    /// <inheritdoc cref="IGameSettingsService.Current"/>
    public GameSettings Current { get; private set; }

    #endregion Properties

    #region Public Methods

    /// <inheritdoc cref="IGameSettingsService.ApplyDisplay"/>
    public void ApplyDisplay(GameSettings settings)
    {
        Screen.fullScreenMode = ToFullScreenMode(settings.DisplayMode);
        Screen.SetResolution(settings.Width, settings.Height, Screen.fullScreenMode);
        QualitySettings.vSyncCount = settings.VSync ? 1 : 0;
    }

    /// <inheritdoc cref="IGameSettingsService.SaveDisplay"/>
    public void SaveDisplay(GameSettings settings)
    {
        ApplyDisplay(settings);
        Current = new GameSettings(
            settings.DisplayMode,
            settings.Width,
            settings.Height,
            settings.VSync,
            Current.Master,
            Current.Music,
            Current.Effects,
            Current.TextScale);
        PlayerPrefs.SetInt(SavedKey, 1);
        Write(Current);
        Persist();
    }

    /// <inheritdoc cref="IGameSettingsService.ApplyAudio"/>
    public void ApplyAudio(float master, float music, float effects)
    {
        var listener = AudioLevels.Listener(master);
        var musicBus = AudioLevels.Bus(music);
        var effectsBus = AudioLevels.Bus(effects);
        AudioListener.volume = listener;
        MenuBackdrop.Instance?.ApplyVolumes(listener, musicBus, effectsBus);
        Current = new GameSettings(
            Current.DisplayMode,
            Current.Width,
            Current.Height,
            Current.VSync,
            listener,
            musicBus,
            effectsBus,
            Current.TextScale);
        Write(Current);
    }

    /// <inheritdoc cref="IGameSettingsService.ApplyTextScale"/>
    public void ApplyTextScale(int textScale)
    {
        textScale = Mathf.Clamp(textScale, 0, 2);
        Current = new GameSettings(
            Current.DisplayMode,
            Current.Width,
            Current.Height,
            Current.VSync,
            Current.Master,
            Current.Music,
            Current.Effects,
            textScale);
        Write(Current);
    }

    /// <inheritdoc cref="IGameSettingsService.Persist"/>
    public void Persist()
    {
        PlayerPrefs.Save();
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Читает звук и текст всегда, а режим окна только после сохранения
    /// </summary>
    /// <returns>Сохранённые или исходные настройки</returns>
    GameSettings Load()
    {
        var defaults = GameSettings.CreateDefault();
        var displaySaved = PlayerPrefs.GetInt(SavedKey, 0) != 0;
        return new GameSettings(
            displaySaved ? (DisplayModeKind)PlayerPrefs.GetInt(DisplayModeKey, (int)defaults.DisplayMode) : defaults.DisplayMode,
            displaySaved ? PlayerPrefs.GetInt(WidthKey, defaults.Width) : defaults.Width,
            displaySaved ? PlayerPrefs.GetInt(HeightKey, defaults.Height) : defaults.Height,
            displaySaved ? PlayerPrefs.GetInt(VSyncKey, defaults.VSync ? 1 : 0) == 1 : defaults.VSync,
            PlayerPrefs.GetFloat(MasterKey, defaults.Master),
            PlayerPrefs.GetFloat(MusicKey, defaults.Music),
            PlayerPrefs.GetFloat(EffectsKey, defaults.Effects),
            PlayerPrefs.GetInt(TextScaleKey, defaults.TextScale));
    }

    /// <summary>
    /// Пишет набор в память PlayerPrefs
    /// </summary>
    /// <param name="settings">Набор для записи</param>
    void Write(GameSettings settings)
    {
        PlayerPrefs.SetInt(DisplayModeKey, (int)settings.DisplayMode);
        PlayerPrefs.SetInt(WidthKey, settings.Width);
        PlayerPrefs.SetInt(HeightKey, settings.Height);
        PlayerPrefs.SetInt(VSyncKey, settings.VSync ? 1 : 0);
        PlayerPrefs.SetFloat(MasterKey, settings.Master);
        PlayerPrefs.SetFloat(MusicKey, settings.Music);
        PlayerPrefs.SetFloat(EffectsKey, settings.Effects);
        PlayerPrefs.SetInt(TextScaleKey, settings.TextScale);
    }

    /// <summary>
    /// Переводит режим меню в режим экрана Unity
    /// </summary>
    /// <param name="mode">Режим из настроек</param>
    /// <returns>Режим окна Unity</returns>
    static FullScreenMode ToFullScreenMode(DisplayModeKind mode)
    {
        switch (mode)
        {
            case DisplayModeKind.Windowed:
                return FullScreenMode.Windowed;
            case DisplayModeKind.Exclusive:
                return FullScreenMode.ExclusiveFullScreen;
            default:
                return FullScreenMode.FullScreenWindow;
        }
    }

    #endregion Private Methods
}
}
