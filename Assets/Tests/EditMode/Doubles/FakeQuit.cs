namespace Ekpiroza
{
    /// <summary>
    /// Выход без закрытия редактора
    /// </summary>
    internal sealed class FakeQuit : IAppQuit
    {
        #region Public Methods

        /// <inheritdoc cref="IAppQuit.Quit"/>
        public void Quit()
        {
        }

        #endregion Public Methods
    }
}
