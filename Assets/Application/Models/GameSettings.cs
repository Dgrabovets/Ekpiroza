namespace Ekpiroza
{
    /// <summary>
    /// Сохранённые настройки игры
    /// </summary>
    /// <param name="DisplayMode">Режим окна</param>
    /// <param name="Width">Ширина в пикселях</param>
    /// <param name="Height">Высота в пикселях</param>
    /// <param name="Master">Общая громкость от 0 до 1</param>
    /// <param name="Music">Громкость музыки от 0 до 1</param>
    /// <param name="Effects">Громкость эффектов от 0 до 1</param>
    /// <param name="TextScale">Размер текста: 0 мелкий, 1 обычный, 2 крупный</param>
    /// <param name="ReduceMotion">Выключить переходы и угли</param>
    /// <param name="Brightness">Яркость фона: 0 обычная, 1 темнее, 2 очень тёмная</param>
    /// <param name="MusicTrack">Номер трека музыки от 0 до 2</param>
    /// <param name="UiSounds">Играют ли короткие звуки кнопок</param>
    /// <param name="VoiceSpeed">Скорость голосов: 0 медленно, 1 обычно, 2 быстро, 3 сразу</param>
    /// <param name="HighContrast">Повышенный контраст текста и рамок</param>
    /// <param name="PlainFont">Простой шрифт вместо декоративного в заголовках</param>
    public sealed record GameSettings(
        DisplayModeEnum DisplayMode,
        int Width,
        int Height,
        float Master,
        float Music,
        float Effects,
        int TextScale,
        bool ReduceMotion,
        int Brightness,
        int MusicTrack,
        bool UiSounds,
        int VoiceSpeed,
        bool HighContrast,
        bool PlainFont)
    {
        #region Public Methods

        /// <summary>
        /// Настройки первого запуска
        /// </summary>
        /// <returns>Окно без рамки, 1920×1080, обычный текст, первый трек, звуки кнопок включены</returns>
        public static GameSettings CreateDefault()
        {
            return new GameSettings(
                DisplayModeEnum.Borderless,
                1920,
                1080,
                1f,
                0.8f,
                0.8f,
                1,
                false,
                0,
                0,
                true,
                1,
                false,
                false);
        }

        #endregion Public Methods
    }
}
