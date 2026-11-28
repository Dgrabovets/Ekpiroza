namespace Ekpiroza
{
    /// <summary>
    /// Выход из игры через Unity
    /// </summary>
    public sealed class AppQuit : IAppQuit
    {
        #region Public Methods

        /// <inheritdoc cref="IAppQuit.Quit"/>
        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            UnityEngine.Application.Quit();
#endif
        }

        #endregion Public Methods
    }
}
