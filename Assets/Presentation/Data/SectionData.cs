using System;
using UnityEngine;

namespace Ekpiroza
{
    /// <summary>
    /// Блок текста на листе в ассете содержимого
    /// </summary>
    [Serializable]
    public sealed class SectionData
    {
        #region Fields

        /// <summary>
        /// Заголовок блока
        /// </summary>
        [SerializeField] string _heading;

        /// <summary>
        /// Текст блока
        /// </summary>
        [SerializeField, TextArea(3, 8)] string _body;

        #endregion Fields

        #region Public Methods

        /// <summary>
        /// Собирает блок для игры
        /// </summary>
        /// <returns>Блок</returns>
        public StorySection ToDomain()
        {
            return new StorySection(_heading, _body);
        }

        #endregion Public Methods
    }
}
