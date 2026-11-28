namespace Ekpiroza
{
    /// <summary>
    /// Реплика внутреннего голоса
    /// </summary>
    public sealed class VoiceLine
    {
        #region Constructors

        /// <summary>
        /// Создаёт реплику
        /// </summary>
        /// <param name="speaker">Имя голоса</param>
        /// <param name="text">Слова</param>
        /// <param name="isDanger">Голос предупреждает об опасности</param>
        public VoiceLine(string speaker, string text, bool isDanger = false)
        {
            Speaker = speaker;
            Text = text;
            IsDanger = isDanger;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Имя голоса
        /// </summary>
        public string Speaker { get; }

        /// <summary>
        /// Слова
        /// </summary>
        public string Text { get; }

        /// <summary>
        /// Голос предупреждает об опасности
        /// </summary>
        public bool IsDanger { get; }

        #endregion Properties
    }
}
