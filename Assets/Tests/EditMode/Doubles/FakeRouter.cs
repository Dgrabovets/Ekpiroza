namespace Ekpiroza
{
    /// <summary>
    /// Переход без загрузки сцены
    /// </summary>
    internal sealed class FakeRouter : ISceneRouter
    {
        #region Public Methods

        /// <inheritdoc cref="ISceneRouter.Open"/>
        public void Open(string sceneName)
        {
        }

        #endregion Public Methods
    }
}
