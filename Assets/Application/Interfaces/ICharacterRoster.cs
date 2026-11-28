using System.Collections.Generic;

namespace Ekpiroza
{
    /// <summary>
    /// Герои, которых можно выбрать
    /// </summary>
    public interface ICharacterRoster
    {
        /// <summary>
        /// Герои в порядке карточек
        /// </summary>
        /// <returns>Список героев</returns>
        IReadOnlyList<CharacterInfo> All();
    }
}
