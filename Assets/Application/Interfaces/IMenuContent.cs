using System.Collections.Generic;

namespace Ekpiroza
{
    /// <summary>
    /// Тексты главного меню и листов «Об игре» и «Об авторе»
    /// </summary>
    public interface IMenuContent
    {
        /// <summary>
        /// Голоса справа в главном меню
        /// </summary>
        IReadOnlyList<VoiceLine> Voices { get; }

        /// <summary>
        /// Тексты листа для экрана
        /// </summary>
        /// <param name="screen">Экран «Об игре» или «Об авторе»</param>
        /// <returns>Заголовок, подзаголовок и блоки</returns>
        StoryCopy For(MenuScreenEnum screen);
    }
}
