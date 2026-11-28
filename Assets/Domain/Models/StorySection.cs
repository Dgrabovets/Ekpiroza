namespace Ekpiroza
{
    /// <summary>
    /// Заголовок и текст одного блока на листе
    /// </summary>
    public sealed class StorySection
    {
        #region Constructors

        /// <summary>
        /// Создаёт блок текста
        /// </summary>
        /// <param name="heading">Заголовок слева</param>
        /// <param name="body">Текст справа</param>
        public StorySection(string heading, string body)
        {
            Heading = heading;
            Body = body;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Заголовок слева
        /// </summary>
        public string Heading { get; }

        /// <summary>
        /// Текст справа
        /// </summary>
        public string Body { get; }

        #endregion Properties
    }
}
