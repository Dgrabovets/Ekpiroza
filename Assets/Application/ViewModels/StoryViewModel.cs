using System.Collections.Generic;
using Unity.AppUI.MVVM;

namespace Ekpiroza
{
    /// <summary>
    /// Текст листа и возврат в меню
    /// </summary>
    [ObservableObject]
    public partial class StoryViewModel
    {
        #region Fields

        /// <summary>
        /// Переход между сценами
        /// </summary>
        readonly ISceneRouter _router;

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Берёт текст текущего экрана
        /// </summary>
        /// <param name="screen">Экран этой сцены</param>
        /// <param name="router">Переход между сценами</param>
        /// <param name="content">Тексты листов</param>
        public StoryViewModel(MenuScreenContext screen, ISceneRouter router, IMenuContent content)
        {
            _router = router;
            var copy = content.For(screen.Screen);
            Title = copy.Title;
            Lead = copy.Lead;
            Sections = copy.Sections;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Заголовок листа
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// Строка под заголовком
        /// </summary>
        public string Lead { get; }

        /// <summary>
        /// Блоки слева и справа
        /// </summary>
        public IReadOnlyList<StorySection> Sections { get; }

        #endregion Properties

        #region Private Methods

        /// <summary>
        /// Возвращает в главное меню
        /// </summary>
        [ICommand]
        void GoBack()
        {
            _router.Open(SceneNames.MAIN_MENU);
        }

        #endregion Private Methods
    }
}
