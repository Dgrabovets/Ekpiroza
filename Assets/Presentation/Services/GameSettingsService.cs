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
        const string DISPLAY_MODE_KEY = "ekpiroza.displayMode";

        /// <summary>
        /// Ключ ширины
        /// </summary>
        const string WIDTH_KEY = "ekpiroza.width";

        /// <summary>
        /// Ключ высоты
        /// </summary>
        const string HEIGHT_KEY = "ekpiroza.height";

        /// <summary>
        /// Ключ общей громкости
        /// </summary>
        const string MASTER_KEY = "ekpiroza.master";

        /// <summary>
        /// Ключ громкости музыки
        /// </summary>
        const string MUSIC_KEY = "ekpiroza.music";

        /// <summary>
        /// Ключ громкости эффектов
        /// </summary>
        const string EFFECTS_KEY = "ekpiroza.effects";

        /// <summary>
        /// Ключ размера текста
        /// </summary>
        const string TEXT_SCALE_KEY = "ekpiroza.textScale";

        /// <summary>
        /// Ключ выключения анимации
        /// </summary>
        const string REDUCE_MOTION_KEY = "ekpiroza.reduceMotion";

        /// <summary>
        /// Ключ яркости фона
        /// </summary>
        const string BRIGHTNESS_KEY = "ekpiroza.brightness";

        /// <summary>
        /// Ключ трека музыки
        /// </summary>
        const string MUSIC_TRACK_KEY = "ekpiroza.musicTrack";

        /// <summary>
        /// Ключ звуков кнопок
        /// </summary>
        const string UI_SOUNDS_KEY = "ekpiroza.uiSounds";

        /// <summary>
        /// Ключ скорости голосов
        /// </summary>
        const string VOICE_SPEED_KEY = "ekpiroza.voiceSpeed";

        /// <summary>
        /// Ключ повышенного контраста
        /// </summary>
        const string HIGH_CONTRAST_KEY = "ekpiroza.highContrast";

        /// <summary>
        /// Ключ простого шрифта
        /// </summary>
        const string PLAIN_FONT_KEY = "ekpiroza.plainFont";

        /// <summary>
        /// Ключ признака, что режим окна уже сохраняли
        /// </summary>
        const string SAVED_KEY = "ekpiroza.settingsSaved";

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
            if (MenuBackdrop.Instance != null)
            {
                MenuBackdrop.Instance.ApplyVolumes(Current.Master, Current.Music, Current.Effects);
                MenuBackdrop.Instance.ApplyPreferences(Current.MusicTrack, Current.UiSounds);
            }

            if (_displayRestored)
                return;

            _displayRestored = true;
            if (PlayerPrefs.GetInt(SAVED_KEY, 0) == 0)
                return;

            ApplyDisplay(Current);
        }

        #endregion Constructors

        #region Properties

        /// <inheritdoc cref="IGameSettingsService.Current"/>
        public GameSettings Current { get; private set; }

        #endregion Properties

        #region Public Methods

        /// <summary>
        /// Забывает, что режим окна уже восстановлен, при входе в Play без перезагрузки домена
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset()
        {
            _displayRestored = false;
        }

        /// <inheritdoc cref="IGameSettingsService.ApplyDisplay"/>
        public void ApplyDisplay(GameSettings settings)
        {
            var mode = ToFullScreenMode(settings.DisplayMode);
            var width = settings.Width;
            var height = settings.Height;
            if (mode == FullScreenMode.FullScreenWindow)
            {
                var desktop = Screen.mainWindowDisplayInfo;
                width = desktop.width;
                height = desktop.height;
            }

            Screen.SetResolution(width, height, mode);
        }

        /// <inheritdoc cref="IGameSettingsService.SaveDisplay"/>
        public void SaveDisplay(GameSettings settings)
        {
            ApplyDisplay(settings);
            Current = Current with
            {
                DisplayMode = settings.DisplayMode,
                Width = settings.Width,
                Height = settings.Height
            };
            PlayerPrefs.SetInt(SAVED_KEY, 1);
            Write(Current);
            Persist();
        }

        /// <inheritdoc cref="IGameSettingsService.ApplyAudio"/>
        public void ApplyAudio(float master, float music, float effects)
        {
            var listener = Mathf.Clamp01(master);
            var musicBus = Mathf.Clamp01(music);
            var effectsBus = Mathf.Clamp01(effects);
            AudioListener.volume = listener;
            if (MenuBackdrop.Instance != null)
                MenuBackdrop.Instance.ApplyVolumes(listener, musicBus, effectsBus);
            Current = Current with { Master = listener, Music = musicBus, Effects = effectsBus };
            Write(Current);
        }

        /// <inheritdoc cref="IGameSettingsService.ApplyTextScale"/>
        public void ApplyTextScale(int textScale)
        {
            textScale = Mathf.Clamp(textScale, 0, 2);
            Current = Current with { TextScale = textScale };
            Write(Current);
        }

        /// <inheritdoc cref="IGameSettingsService.ApplyPreferences"/>
        public void ApplyPreferences(GameSettings settings)
        {
            Current = Current with
            {
                ReduceMotion = settings.ReduceMotion,
                Brightness = settings.Brightness,
                MusicTrack = settings.MusicTrack,
                UiSounds = settings.UiSounds,
                VoiceSpeed = settings.VoiceSpeed,
                HighContrast = settings.HighContrast,
                PlainFont = settings.PlainFont
            };
            if (MenuBackdrop.Instance != null)
                MenuBackdrop.Instance.ApplyPreferences(Current.MusicTrack, Current.UiSounds);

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
        /// Читает звук и текст всегда, а режим окна после сохранения. Пока его не сохраняли, берёт то, что на экране сейчас
        /// </summary>
        /// <returns>Сохранённые или текущие настройки</returns>
        GameSettings Load()
        {
            var defaults = GameSettings.CreateDefault();
            var displaySaved = PlayerPrefs.GetInt(SAVED_KEY, 0) != 0;
            return new GameSettings(
                displaySaved ? (DisplayModeEnum)PlayerPrefs.GetInt(DISPLAY_MODE_KEY, (int)defaults.DisplayMode) : ToMode(Screen.fullScreenMode),
                displaySaved ? PlayerPrefs.GetInt(WIDTH_KEY, defaults.Width) : Screen.width,
                displaySaved ? PlayerPrefs.GetInt(HEIGHT_KEY, defaults.Height) : Screen.height,
                PlayerPrefs.GetFloat(MASTER_KEY, defaults.Master),
                PlayerPrefs.GetFloat(MUSIC_KEY, defaults.Music),
                PlayerPrefs.GetFloat(EFFECTS_KEY, defaults.Effects),
                PlayerPrefs.GetInt(TEXT_SCALE_KEY, defaults.TextScale),
                PlayerPrefs.GetInt(REDUCE_MOTION_KEY, defaults.ReduceMotion ? 1 : 0) == 1,
                PlayerPrefs.GetInt(BRIGHTNESS_KEY, defaults.Brightness),
                PlayerPrefs.GetInt(MUSIC_TRACK_KEY, defaults.MusicTrack),
                PlayerPrefs.GetInt(UI_SOUNDS_KEY, defaults.UiSounds ? 1 : 0) == 1,
                PlayerPrefs.GetInt(VOICE_SPEED_KEY, defaults.VoiceSpeed),
                PlayerPrefs.GetInt(HIGH_CONTRAST_KEY, defaults.HighContrast ? 1 : 0) == 1,
                PlayerPrefs.GetInt(PLAIN_FONT_KEY, defaults.PlainFont ? 1 : 0) == 1);
        }

        /// <summary>
        /// Пишет набор в память PlayerPrefs
        /// </summary>
        /// <param name="settings">Набор для записи</param>
        void Write(GameSettings settings)
        {
            PlayerPrefs.SetInt(DISPLAY_MODE_KEY, (int)settings.DisplayMode);
            PlayerPrefs.SetInt(WIDTH_KEY, settings.Width);
            PlayerPrefs.SetInt(HEIGHT_KEY, settings.Height);
            PlayerPrefs.SetFloat(MASTER_KEY, settings.Master);
            PlayerPrefs.SetFloat(MUSIC_KEY, settings.Music);
            PlayerPrefs.SetFloat(EFFECTS_KEY, settings.Effects);
            PlayerPrefs.SetInt(TEXT_SCALE_KEY, settings.TextScale);
            PlayerPrefs.SetInt(REDUCE_MOTION_KEY, settings.ReduceMotion ? 1 : 0);
            PlayerPrefs.SetInt(BRIGHTNESS_KEY, settings.Brightness);
            PlayerPrefs.SetInt(MUSIC_TRACK_KEY, settings.MusicTrack);
            PlayerPrefs.SetInt(UI_SOUNDS_KEY, settings.UiSounds ? 1 : 0);
            PlayerPrefs.SetInt(VOICE_SPEED_KEY, settings.VoiceSpeed);
            PlayerPrefs.SetInt(HIGH_CONTRAST_KEY, settings.HighContrast ? 1 : 0);
            PlayerPrefs.SetInt(PLAIN_FONT_KEY, settings.PlainFont ? 1 : 0);
        }

        /// <summary>
        /// Переводит режим экрана Unity в режим меню
        /// </summary>
        /// <param name="mode">Режим окна Unity</param>
        /// <returns>Режим из настроек</returns>
        static DisplayModeEnum ToMode(FullScreenMode mode)
        {
            switch (mode)
            {
                case FullScreenMode.Windowed:
                case FullScreenMode.MaximizedWindow:
                    return DisplayModeEnum.Windowed;
                case FullScreenMode.ExclusiveFullScreen:
                    return DisplayModeEnum.Exclusive;
                default:
                    return DisplayModeEnum.Borderless;
            }
        }

        /// <summary>
        /// Переводит режим меню в режим экрана Unity
        /// </summary>
        /// <param name="mode">Режим из настроек</param>
        /// <returns>Режим окна Unity</returns>
        static FullScreenMode ToFullScreenMode(DisplayModeEnum mode)
        {
            switch (mode)
            {
                case DisplayModeEnum.Windowed:
                    return FullScreenMode.Windowed;
                case DisplayModeEnum.Exclusive:
                    return FullScreenMode.ExclusiveFullScreen;
                default:
                    return FullScreenMode.FullScreenWindow;
            }
        }

        #endregion Private Methods
    }
}
