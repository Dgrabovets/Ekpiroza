namespace Ekpiroza
{
    /// <summary>
    /// Хранит настройки и применяет их к игре
    /// </summary>
    public interface IGameSettingsService
    {
        /// <summary>
        /// Последние сохранённые настройки
        /// </summary>
        GameSettings Current { get; }

        /// <summary>
        /// Меняет режим окна, не записывая его
        /// </summary>
        /// <param name="settings">Настройки, из которых берутся режим и размер</param>
        void ApplyDisplay(GameSettings settings);

        /// <summary>
        /// Записывает режим окна и оставляет его на экране
        /// </summary>
        /// <param name="settings">Настройки экрана, которые нужно запомнить</param>
        void SaveDisplay(GameSettings settings);

        /// <summary>
        /// Сразу меняет громкость и обновляет её в памяти
        /// </summary>
        /// <param name="master">Общая громкость от 0 до 1</param>
        /// <param name="music">Громкость музыки от 0 до 1</param>
        /// <param name="effects">Громкость эффектов от 0 до 1</param>
        void ApplyAudio(float master, float music, float effects);

        /// <summary>
        /// Сразу меняет размер текста и обновляет его в памяти
        /// </summary>
        /// <param name="textScale">0 мелкий, 1 обычный, 2 крупный</param>
        void ApplyTextScale(int textScale);

        /// <summary>
        /// Сразу применяет и запоминает остальные настройки: трек, звуки кнопок, яркость, анимацию, скорость голосов, контраст и шрифт
        /// </summary>
        /// <param name="settings">Настройки, из которых берутся эти значения</param>
        void ApplyPreferences(GameSettings settings);

        /// <summary>
        /// Сбрасывает настройки из памяти на диск
        /// </summary>
        void Persist();
    }
}
