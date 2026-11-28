namespace Ekpiroza
{
    /// <summary>
    /// Какой экран открыт в текущей сцене
    /// </summary>
    public sealed class MenuScreenContext
    {
        #region Constructors

        /// <summary>
        /// Создаёт контекст экрана
        /// </summary>
        /// <param name="screen">Экран этой сцены</param>
        public MenuScreenContext(MenuScreenEnum screen)
        {
            Screen = screen;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Экран этой сцены
        /// </summary>
        public MenuScreenEnum Screen { get; }

        #endregion Properties
    }
}
