using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ekpiroza
{
    /// <summary>
    /// Герои на выбор. Правится в инспекторе
    /// </summary>
    [CreateAssetMenu(menuName = "Ekpiroza/Character Roster", fileName = "CharacterRoster")]
    public sealed class CharacterRosterAsset : ScriptableObject, ICharacterRoster
    {
        #region Fields

        /// <summary>
        /// Герои в порядке карточек
        /// </summary>
        [SerializeField] List<CharacterData> _characters = new List<CharacterData>();

        #endregion Fields

        #region Public Methods

        /// <inheritdoc cref="ICharacterRoster.All"/>
        public IReadOnlyList<CharacterInfo> All()
        {
            return _characters.Select(character => character.ToDomain()).ToList();
        }

        #endregion Public Methods
    }
}
