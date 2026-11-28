namespace Ekpiroza
{
    /// <summary>
    /// Звук без вывода
    /// </summary>
    internal sealed class FakeSound : IUiSound
    {
        #region Properties

        /// <inheritdoc cref="IUiSound.HasMusic"/>
        public bool HasMusic => true;

        #endregion Properties

        #region Public Methods

        /// <inheritdoc cref="IUiSound.Play"/>
        public void Play(UiSoundEnum kind)
        {
        }

        #endregion Public Methods
    }
}
