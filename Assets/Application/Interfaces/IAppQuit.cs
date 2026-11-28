namespace Ekpiroza
{
    /// <summary>
    /// Выход из игры
    /// </summary>
    public interface IAppQuit
    {
        /// <summary>
        /// Закрывает игру, а в редакторе останавливает режим игры
        /// </summary>
        void Quit();
    }
}
