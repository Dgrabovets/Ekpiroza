using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ekpiroza
{
    /// <summary>
    /// Лист «Об игре» или «Об авторе» в ассете содержимого
    /// </summary>
    [Serializable]
    public sealed class StoryPageData
    {
        #region Fields

        /// <summary>
        /// Экран, которому принадлежит лист
        /// </summary>
        [SerializeField] MenuScreenEnum _screen;

        /// <summary>
        /// Заголовок
        /// </summary>
        [SerializeField] string _title;

        /// <summary>
        /// Строка под заголовком
        /// </summary>
        [SerializeField] string _lead;

        /// <summary>
        /// Блоки сверху вниз
        /// </summary>
        [SerializeField] List<SectionData> _sections = new List<SectionData>();

        #endregion Fields

        #region Properties

        /// <summary>
        /// Экран, которому принадлежит лист
        /// </summary>
        public MenuScreenEnum Screen => _screen;

        #endregion Properties

        #region Public Methods

        /// <summary>
        /// Собирает тексты листа для игры
        /// </summary>
        /// <returns>Тексты листа</returns>
        public StoryCopy ToDomain()
        {
            return new StoryCopy(_title, _lead, _sections.Select(section => section.ToDomain()).ToList());
        }

        #endregion Public Methods
    }
}
