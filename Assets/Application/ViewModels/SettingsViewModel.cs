using System.Collections.Generic;
using Unity.AppUI.MVVM;
using UnityEngine;

namespace Ekpiroza
{
    /// <summary>
    /// Черновик настроек, живой звук и подтверждение режима окна
    /// </summary>
    [ObservableObject]
    public partial class SettingsViewModel
    {
        #region Constants

        /// <summary>
        /// Сколько секунд даётся, чтобы оставить новый режим окна
        /// </summary>
        public const int CONFIRM_DURATION = 15;

        /// <summary>
        /// Ключ раздела экрана
        /// </summary>
        public const string SCREEN_SECTION = "screen";

        /// <summary>
        /// Ключ раздела звука
        /// </summary>
        public const string SOUND_SECTION = "sound";

        /// <summary>
        /// Ключ раздела текста
        /// </summary>
        public const string TEXT_SECTION = "text";

        /// <summary>
        /// Ключ окна
        /// </summary>
        public const string WINDOWED = "windowed";

        /// <summary>
        /// Ключ окна без рамки
        /// </summary>
        public const string BORDERLESS = "borderless";

        /// <summary>
        /// Ключ полного экрана
        /// </summary>
        public const string EXCLUSIVE = "exclusive";

        #endregion Constants

        #region Fields

        /// <summary>
        /// Хранилище настроек
        /// </summary>
        readonly IGameSettingsService _settings;

        /// <summary>
        /// Переход между сценами
        /// </summary>
        readonly ISceneRouter _router;

        /// <summary>
        /// Короткие звуки интерфейса
        /// </summary>
        readonly IUiSound _sound;

        /// <summary>
        /// Настройки экрана, к которым вернётся отмена
        /// </summary>
        GameSettings _revertDisplay;

        /// <summary>
        /// Выбранный раздел: экран, звук или текст
        /// </summary>
        [ObservableProperty]
        string _section;

        /// <summary>
        /// Ключ режима окна
        /// </summary>
        [ObservableProperty]
        string _displayMode;

        /// <summary>
        /// Ключ разрешения, ширина на высоту
        /// </summary>
        [ObservableProperty]
        string _resolution;

        /// <summary>
        /// Общая громкость от 0 до 1
        /// </summary>
        [ObservableProperty]
        float _master;

        /// <summary>
        /// Громкость музыки от 0 до 1
        /// </summary>
        [ObservableProperty]
        float _music;

        /// <summary>
        /// Громкость эффектов от 0 до 1
        /// </summary>
        [ObservableProperty]
        float _effects;

        /// <summary>
        /// Размер текста: 0 мелкий, 1 обычный, 2 крупный
        /// </summary>
        [ObservableProperty]
        int _textScale;

        /// <summary>
        /// Яркость фона: 0 обычная, 1 темнее, 2 очень тёмная
        /// </summary>
        [ObservableProperty]
        int _brightness;

        /// <summary>
        /// Выключить переходы и угли
        /// </summary>
        [ObservableProperty]
        bool _reduceMotion;

        /// <summary>
        /// Номер трека музыки от 0 до 2
        /// </summary>
        [ObservableProperty]
        int _musicTrack;

        /// <summary>
        /// Играют ли короткие звуки кнопок
        /// </summary>
        [ObservableProperty]
        bool _uiSounds;

        /// <summary>
        /// Скорость голосов: 0 медленно, 1 обычно, 2 быстро, 3 сразу
        /// </summary>
        [ObservableProperty]
        int _voiceSpeed;

        /// <summary>
        /// Повышенный контраст текста и рамок
        /// </summary>
        [ObservableProperty]
        bool _highContrast;

        /// <summary>
        /// Простой шрифт вместо декоративного в заголовках
        /// </summary>
        [ObservableProperty]
        bool _plainFont;

        /// <summary>
        /// Можно ли применить режим окна
        /// </summary>
        [ObservableProperty]
        bool _canApply;

        /// <summary>
        /// Показан ли вопрос, оставить ли новый режим
        /// </summary>
        [ObservableProperty]
        bool _confirmVisible;

        /// <summary>
        /// Секунд до возврата прежнего режима
        /// </summary>
        [ObservableProperty]
        int _confirmSeconds;

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Читает сохранённые настройки и список разрешений
        /// </summary>
        /// <param name="settings">Хранилище настроек</param>
        /// <param name="router">Переход между сценами</param>
        /// <param name="sound">Короткие звуки интерфейса</param>
        public SettingsViewModel(IGameSettingsService settings, ISceneRouter router, IUiSound sound)
        {
            _settings = settings;
            _router = router;
            _sound = sound;
            ResolutionKeys = CollectResolutions(settings.Current);
            CopyFrom(settings.Current);
            _section = SCREEN_SECTION;
            RefreshCanApply();
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Ключи разрешений для списка
        /// </summary>
        public IReadOnlyList<string> ResolutionKeys { get; }

        #endregion Properties

        #region Public Methods

        /// <summary>
        /// Открывает раздел настроек
        /// </summary>
        /// <param name="section">Ключ раздела</param>
        public void SelectSection(string section)
        {
            Section = section;
        }

        /// <summary>
        /// Ставит черновик режима окна
        /// </summary>
        /// <param name="mode">Ключ режима</param>
        public void SetDisplayMode(string mode)
        {
            if (ConfirmVisible)
                return;

            DisplayMode = mode;
            RefreshCanApply();
        }

        /// <summary>
        /// Ставит черновик разрешения
        /// </summary>
        /// <param name="resolution">Ключ ширины и высоты</param>
        public void SetResolution(string resolution)
        {
            if (ConfirmVisible)
                return;

            Resolution = resolution;
            RefreshCanApply();
        }

        /// <summary>
        /// Сразу меняет общую громкость
        /// </summary>
        /// <param name="value">Громкость от 0 до 1</param>
        public void SetMaster(float value)
        {
            Master = value;
            _settings.ApplyAudio(Master, Music, Effects);
        }

        /// <summary>
        /// Сразу меняет громкость музыки
        /// </summary>
        /// <param name="value">Громкость от 0 до 1</param>
        public void SetMusic(float value)
        {
            Music = value;
            _settings.ApplyAudio(Master, Music, Effects);
        }

        /// <summary>
        /// Сразу меняет громкость эффектов
        /// </summary>
        /// <param name="value">Громкость от 0 до 1</param>
        public void SetEffects(float value)
        {
            Effects = value;
            _settings.ApplyAudio(Master, Music, Effects);
            _sound.Play(UiSoundEnum.Click);
        }

        /// <summary>
        /// Сразу меняет размер текста
        /// </summary>
        /// <param name="scale">0 мелкий, 1 обычный, 2 крупный</param>
        public void SetTextScale(int scale)
        {
            TextScale = Mathf.Clamp(scale, 0, 2);
            _settings.ApplyTextScale(TextScale);
        }

        /// <summary>
        /// Сразу меняет яркость фона
        /// </summary>
        /// <param name="value">0 обычная, 1 темнее, 2 очень тёмная</param>
        public void SetBrightness(int value)
        {
            Brightness = Mathf.Clamp(value, 0, 2);
            Store();
        }

        /// <summary>
        /// Сразу включает или выключает анимацию
        /// </summary>
        /// <param name="enabled">Выключить переходы и угли</param>
        public void SetReduceMotion(bool enabled)
        {
            ReduceMotion = enabled;
            Store();
        }

        /// <summary>
        /// Сразу меняет трек музыки
        /// </summary>
        /// <param name="track">Номер трека от 0 до 2</param>
        public void SetMusicTrack(int track)
        {
            MusicTrack = Mathf.Clamp(track, 0, 2);
            Store();
        }

        /// <summary>
        /// Сразу включает или выключает звуки кнопок
        /// </summary>
        /// <param name="enabled">Играют ли звуки</param>
        public void SetUiSounds(bool enabled)
        {
            UiSounds = enabled;
            Store();
        }

        /// <summary>
        /// Сразу меняет скорость голосов
        /// </summary>
        /// <param name="speed">0 медленно, 1 обычно, 2 быстро, 3 сразу</param>
        public void SetVoiceSpeed(int speed)
        {
            VoiceSpeed = Mathf.Clamp(speed, 0, 3);
            Store();
        }

        /// <summary>
        /// Сразу включает или выключает повышенный контраст
        /// </summary>
        /// <param name="enabled">Повышенный контраст</param>
        public void SetHighContrast(bool enabled)
        {
            HighContrast = enabled;
            Store();
        }

        /// <summary>
        /// Сразу меняет шрифт заголовков
        /// </summary>
        /// <param name="enabled">Простой шрифт вместо декоративного</param>
        public void SetPlainFont(bool enabled)
        {
            PlainFont = enabled;
            Store();
        }

        /// <summary>
        /// Уменьшает таймер подтверждения и возвращает прежний режим, когда время вышло
        /// </summary>
        public void TickConfirm()
        {
            if (!ConfirmVisible)
                return;

            ConfirmSeconds -= 1;
            if (ConfirmSeconds > 0)
                return;

            RevertDisplay();
        }

        /// <summary>
        /// Имя масштаба App UI для текущего размера текста
        /// </summary>
        /// <returns>small, medium или large</returns>
        public string TextScaleName()
        {
            switch (TextScale)
            {
                case 0:
                    return "small";
                case 2:
                    return "large";
                default:
                    return "medium";
            }
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Показывает новый режим и ждёт подтверждения
        /// </summary>
        [ICommand]
        void Apply()
        {
            if (!CanApply)
                return;

            _revertDisplay = _settings.Current;
            _settings.ApplyDisplay(Draft());
            ConfirmVisible = true;
            ConfirmSeconds = CONFIRM_DURATION;
            RefreshCanApply();
        }

        /// <summary>
        /// Оставляет новый режим и записывает его
        /// </summary>
        [ICommand]
        void Keep()
        {
            if (!ConfirmVisible)
                return;

            _settings.SaveDisplay(Draft());
            ConfirmVisible = false;
            ConfirmSeconds = 0;
            RefreshCanApply();
        }

        /// <summary>
        /// Сразу возвращает прежний режим окна
        /// </summary>
        [ICommand]
        void Revert()
        {
            if (ConfirmVisible)
                RevertDisplay();
        }

        /// <summary>
        /// Возвращает исходные настройки и просит подтвердить режим окна
        /// </summary>
        [ICommand]
        void Reset()
        {
            if (ConfirmVisible)
                RevertDisplay();

            var defaults = GameSettings.CreateDefault();
            _settings.ApplyAudio(defaults.Master, defaults.Music, defaults.Effects);
            _settings.ApplyTextScale(defaults.TextScale);
            _settings.ApplyPreferences(defaults);
            CopyFrom(_settings.Current);
            DisplayMode = ToModeKey(defaults.DisplayMode);
            Resolution = Key(defaults.Width, defaults.Height);
            RefreshCanApply();
        }

        /// <summary>
        /// Возвращает прежний режим, если он ещё не подтверждён, записывает настройки и открывает меню
        /// </summary>
        [ICommand]
        void GoBack()
        {
            if (ConfirmVisible)
                RevertDisplay();

            _settings.Persist();
            _router.Open(SceneNames.MAIN_MENU);
        }

        /// <summary>
        /// Возвращает на экран режим, который был до применения
        /// </summary>
        void RevertDisplay()
        {
            if (_revertDisplay == null)
            {
                ConfirmVisible = false;
                ConfirmSeconds = 0;
                return;
            }

            _settings.ApplyDisplay(_revertDisplay);
            DisplayMode = ToModeKey(_revertDisplay.DisplayMode);
            Resolution = Key(_revertDisplay.Width, _revertDisplay.Height);
            ConfirmVisible = false;
            ConfirmSeconds = 0;
            RefreshCanApply();
        }

        /// <summary>
        /// Копирует сохранённые значения в черновик
        /// </summary>
        /// <param name="settings">Сохранённые настройки</param>
        void CopyFrom(GameSettings settings)
        {
            DisplayMode = ToModeKey(settings.DisplayMode);
            Resolution = Key(settings.Width, settings.Height);
            Master = settings.Master;
            Music = settings.Music;
            Effects = settings.Effects;
            TextScale = settings.TextScale;
            Brightness = settings.Brightness;
            ReduceMotion = settings.ReduceMotion;
            MusicTrack = settings.MusicTrack;
            UiSounds = settings.UiSounds;
            VoiceSpeed = settings.VoiceSpeed;
            HighContrast = settings.HighContrast;
            PlainFont = settings.PlainFont;
        }

        /// <summary>
        /// Запоминает остальные настройки и сразу применяет их
        /// </summary>
        void Store()
        {
            _settings.ApplyPreferences(_settings.Current with
            {
                ReduceMotion = ReduceMotion,
                Brightness = Brightness,
                MusicTrack = MusicTrack,
                UiSounds = UiSounds,
                VoiceSpeed = VoiceSpeed,
                HighContrast = HighContrast,
                PlainFont = PlainFont
            });
        }

        /// <summary>
        /// Собирает черновик экрана вместе с уже записанными звуком и текстом
        /// </summary>
        /// <returns>Настройки для применения режима окна</returns>
        GameSettings Draft()
        {
            Parse(Resolution, out var width, out var height);
            return _settings.Current with { DisplayMode = ToMode(DisplayMode), Width = width, Height = height };
        }

        /// <summary>
        /// Включает «Применить», когда черновик экрана отличается от записанного и нет вопроса о режиме
        /// </summary>
        void RefreshCanApply()
        {
            CanApply = !ConfirmVisible && !SameDisplay(_settings.Current);
        }

        /// <summary>
        /// Совпадает ли черновик экрана с записанными настройками
        /// </summary>
        /// <param name="settings">Записанные настройки</param>
        /// <returns>Истина, если режим и размер те же</returns>
        bool SameDisplay(GameSettings settings)
        {
            return ToMode(DisplayMode) == settings.DisplayMode
                && Resolution == Key(settings.Width, settings.Height);
        }

        /// <summary>
        /// Собирает список разрешений и добавляет текущее, если его нет среди системных
        /// </summary>
        /// <param name="current">Сохранённые настройки</param>
        /// <returns>Ключи вида 1920×1080</returns>
        static IReadOnlyList<string> CollectResolutions(GameSettings current)
        {
            var keys = new List<string>();
            var seen = new HashSet<string>();
            foreach (var resolution in Screen.resolutions)
            {
                var key = Key(resolution.width, resolution.height);
                if (!seen.Add(key))
                    continue;

                keys.Add(key);
            }

            var currentKey = Key(current.Width, current.Height);
            if (seen.Add(currentKey))
                keys.Insert(0, currentKey);

            if (keys.Count == 0)
            {
                keys.Add("1920x1080");
                keys.Add("1600x900");
                keys.Add("1280x720");
            }

            return keys;
        }

        /// <summary>
        /// Ключ разрешения
        /// </summary>
        /// <param name="width">Ширина</param>
        /// <param name="height">Высота</param>
        /// <returns>Строка ширины и высоты</returns>
        public static string Key(int width, int height)
        {
            return width + "x" + height;
        }

        /// <summary>
        /// Читает ширину и высоту из ключа
        /// </summary>
        /// <param name="key">Ключ разрешения</param>
        /// <param name="width">Ширина</param>
        /// <param name="height">Высота</param>
        static void Parse(string key, out int width, out int height)
        {
            width = 1920;
            height = 1080;
            if (string.IsNullOrEmpty(key))
                return;

            var parts = key.Split('x');
            if (parts.Length != 2)
                return;

            if (!int.TryParse(parts[0], out var parsedWidth) || !int.TryParse(parts[1], out var parsedHeight) || parsedWidth <= 0 || parsedHeight <= 0)
                return;

            width = parsedWidth;
            height = parsedHeight;
        }

        /// <summary>
        /// Ключ режима окна
        /// </summary>
        /// <param name="mode">Режим</param>
        /// <returns>Ключ для переключателя</returns>
        static string ToModeKey(DisplayModeEnum mode)
        {
            switch (mode)
            {
                case DisplayModeEnum.Windowed:
                    return WINDOWED;
                case DisplayModeEnum.Exclusive:
                    return EXCLUSIVE;
                default:
                    return BORDERLESS;
            }
        }

        /// <summary>
        /// Режим окна по ключу
        /// </summary>
        /// <param name="key">Ключ переключателя</param>
        /// <returns>Режим окна</returns>
        static DisplayModeEnum ToMode(string key)
        {
            switch (key)
            {
                case WINDOWED:
                    return DisplayModeEnum.Windowed;
                case EXCLUSIVE:
                    return DisplayModeEnum.Exclusive;
                default:
                    return DisplayModeEnum.Borderless;
            }
        }

        #endregion Private Methods
    }
}
