namespace Ekpiroza
{
    /// <summary>
    /// Одна запись на листе: название и слова
    /// </summary>
    public sealed class LedgerEntry
    {
        #region Constructors

        /// <summary>
        /// Создаёт запись
        /// </summary>
        /// <param name="label">Название записи</param>
        /// <param name="value">Что в ней написано</param>
        /// <param name="isChanged">Запись переписали после прошлого утра</param>
        public LedgerEntry(string label, string value, bool isChanged = false)
        {
            Label = label;
            Value = value;
            IsChanged = isChanged;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Название записи
        /// </summary>
        public string Label { get; }

        /// <summary>
        /// Что в ней написано
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Запись переписали после прошлого утра
        /// </summary>
        public bool IsChanged { get; }

        #endregion Properties
    }
}
