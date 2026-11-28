namespace Ekpiroza
{
    /// <summary>
    /// Короткие звуки интерфейса
    /// </summary>
    public interface IUiSound
    {
        /// <summary>
        /// Назначен ли трек музыки
        /// </summary>
        bool HasMusic { get; }

        /// <summary>
        /// Короткий звук через канал эффектов
        /// </summary>
        /// <param name="kind">Какой звук</param>
        void Play(UiSoundEnum kind);
    }
}
