using System.Collections.Generic;

namespace Ekpiroza
{
    /// <summary>
    /// Тексты одного листа: заголовок, подзаголовок и блоки
    /// </summary>
    public sealed class StoryCopy
    {
        #region Constructors

        /// <summary>
        /// Создаёт тексты листа
        /// </summary>
        /// <param name="title">Заголовок</param>
        /// <param name="lead">Строка под заголовком</param>
        /// <param name="sections">Блоки сверху вниз</param>
        public StoryCopy(string title, string lead, IReadOnlyList<StorySection> sections)
        {
            Title = title;
            Lead = lead;
            Sections = sections;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Заголовок
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// Строка под заголовком
        /// </summary>
        public string Lead { get; }

        /// <summary>
        /// Блоки сверху вниз
        /// </summary>
        public IReadOnlyList<StorySection> Sections { get; }

        #endregion Properties
    }
}
