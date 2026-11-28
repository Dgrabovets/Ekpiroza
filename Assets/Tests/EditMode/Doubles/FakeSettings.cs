namespace Ekpiroza
{
    /// <summary>
    /// Настройки в памяти, помнят последний применённый режим окна
    /// </summary>
    internal sealed class FakeSettings : IGameSettingsService
    {
        #region Properties

        /// <inheritdoc cref="IGameSettingsService.Current"/>
        public GameSettings Current { get; private set; } = GameSettings.CreateDefault() with { DisplayMode = DisplayModeEnum.Exclusive, Width = 1366, Height = 768, Music = 0.5f, Effects = 0.5f };

        /// <summary>
        /// Последний режим, который попросили применить
        /// </summary>
        public GameSettings Applied { get; private set; }

        #endregion Properties

        #region Public Methods

        /// <inheritdoc cref="IGameSettingsService.ApplyDisplay"/>
        public void ApplyDisplay(GameSettings settings)
        {
            Applied = settings;
        }

        /// <inheritdoc cref="IGameSettingsService.SaveDisplay"/>
        public void SaveDisplay(GameSettings settings)
        {
            Applied = settings;
            Current = settings;
        }

        /// <inheritdoc cref="IGameSettingsService.ApplyAudio"/>
        public void ApplyAudio(float master, float music, float effects)
        {
            Current = Current with { Master = master, Music = music, Effects = effects };
        }

        /// <inheritdoc cref="IGameSettingsService.ApplyTextScale"/>
        public void ApplyTextScale(int textScale)
        {
            Current = Current with { TextScale = textScale };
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
        }

        /// <inheritdoc cref="IGameSettingsService.Persist"/>
        public void Persist()
        {
        }

        #endregion Public Methods
    }
}
