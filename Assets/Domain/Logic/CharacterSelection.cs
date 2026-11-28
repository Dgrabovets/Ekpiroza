namespace Ekpiroza
{
    /// <summary>
    /// Выбор одного героя из списка и доступность кнопки «Далее»
    /// </summary>
    public sealed class CharacterSelection
    {
        #region Constants

        /// <summary>
        /// Никто не выбран
        /// </summary>
        public const int NONE = -1;

        /// <summary>
        /// Готова ли сцена после выбора героя. Пока нет, поэтому «Далее» всегда неактивна
        /// </summary>
        public const bool NEXT_SCENE_READY = false;

        #endregion Constants

        #region Fields

        /// <summary>
        /// Сколько героев на выбор
        /// </summary>
        readonly int _count;

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Создаёт выбор без выбранного героя
        /// </summary>
        /// <param name="count">Сколько героев на выбор</param>
        public CharacterSelection(int count)
        {
            _count = count;
            Selected = NONE;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Индекс выбранного героя или NONE
        /// </summary>
        public int Selected { get; private set; }

        /// <summary>
        /// Можно ли перейти дальше
        /// </summary>
        public bool CanGoNext
        {
            get { return NEXT_SCENE_READY && Selected != NONE; }
        }

        #endregion Properties

        #region Public Methods

        /// <summary>
        /// Выбирает героя. Прежний выбор снимается
        /// </summary>
        /// <param name="index">Индекс героя</param>
        /// <returns>Истина, если выбор изменился</returns>
        public bool Select(int index)
        {
            if (index < 0 || index >= _count || index == Selected)
                return false;

            Selected = index;
            return true;
        }

        /// <summary>
        /// Выбран ли этот герой
        /// </summary>
        /// <param name="index">Индекс героя</param>
        /// <returns>Истина, если выбран</returns>
        public bool IsSelected(int index)
        {
            return index == Selected;
        }

        #endregion Public Methods
    }
}
