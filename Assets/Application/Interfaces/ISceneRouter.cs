namespace Ekpiroza
{
    /// <summary>
    /// Переход между сценами меню
    /// </summary>
    public interface ISceneRouter
    {
        /// <summary>
        /// Открывает сцену по имени из сборки
        /// </summary>
        /// <param name="sceneName">Имя сцены</param>
        void Open(string sceneName);
    }
}
