using System.Collections.Generic;
using Unity.AppUI.MVVM;

namespace Ekpiroza
{
    /// <summary>
    /// Выбор героя: кто выбран, доступна ли «Далее» и возврат в меню
    /// </summary>
    [ObservableObject]
    public partial class CharacterSelectViewModel
    {
        #region Fields

        /// <summary>
        /// Переход между сценами
        /// </summary>
        readonly ISceneRouter _router;

        /// <summary>
        /// Правила выбора
        /// </summary>
        readonly CharacterSelection _selection;

        /// <summary>
        /// Индекс выбранного героя, -1 если никто
        /// </summary>
        [ObservableProperty]
        int _selectedIndex = CharacterSelection.NONE;

        /// <summary>
        /// Можно ли перейти дальше
        /// </summary>
        [ObservableProperty]
        bool _canGoNext;

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Берёт героев из списка
        /// </summary>
        /// <param name="router">Переход между сценами</param>
        /// <param name="roster">Герои на выбор</param>
        public CharacterSelectViewModel(ISceneRouter router, ICharacterRoster roster)
        {
            _router = router;
            Characters = roster.All();
            _selection = new CharacterSelection(Characters.Count);
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Герои в порядке карточек
        /// </summary>
        public IReadOnlyList<CharacterInfo> Characters { get; }

        /// <summary>
        /// Выбранный герой или null
        /// </summary>
        public CharacterInfo Current
        {
            get { return _selection.Selected == CharacterSelection.NONE ? null : Characters[_selection.Selected]; }
        }

        #endregion Properties

        #region Public Methods

        /// <summary>
        /// Выбирает героя. Прежний выбор снимается
        /// </summary>
        /// <param name="index">Индекс героя</param>
        public void SelectCharacter(int index)
        {
            if (!_selection.Select(index))
                return;

            CanGoNext = _selection.CanGoNext;
            SelectedIndex = _selection.Selected;
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Возвращает в главное меню
        /// </summary>
        [ICommand]
        void GoBack()
        {
            _router.Open(SceneNames.MAIN_MENU);
        }

        /// <summary>
        /// Идёт дальше, когда следующая сцена готова
        /// </summary>
        [ICommand]
        void Next()
        {
            // Следующей сцены ещё нет, поэтому кнопка «Далее» неактивна
        }

        #endregion Private Methods
    }
}
