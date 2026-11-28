using System.Collections.Generic;
using Unity.AppUI.MVVM;

namespace Ekpiroza
{
    /// <summary>
    /// Команды главного меню
    /// </summary>
    [ObservableObject]
    public partial class MainMenuViewModel
    {
        #region Fields

        /// <summary>
        /// Переход между сценами
        /// </summary>
        readonly ISceneRouter _router;

        /// <summary>
        /// Выход из игры
        /// </summary>
        readonly IAppQuit _quit;

        /// <summary>
        /// Реплики по ячейкам: у каждого говорящего свой список
        /// </summary>
        readonly List<List<VoiceLine>> _slots = new List<List<VoiceLine>>();

        /// <summary>
        /// Номер круга, с которого берутся реплики
        /// </summary>
        int _round;

        /// <summary>
        /// Реплики на листе сейчас
        /// </summary>
        [ObservableProperty]
        IReadOnlyList<VoiceLine> _voices;

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Создаёт команды переходов
        /// </summary>
        /// <param name="router">Переход между сценами</param>
        /// <param name="content">Тексты меню</param>
        /// <param name="quit">Выход из игры</param>
        public MainMenuViewModel(ISceneRouter router, IMenuContent content, IAppQuit quit)
        {
            _router = router;
            _quit = quit;
            foreach (var voice in content.Voices)
            {
                var slot = _slots.Find(list => list[0].Speaker == voice.Speaker);
                if (slot == null)
                {
                    slot = new List<VoiceLine>();
                    _slots.Add(slot);
                }

                slot.Add(voice);
            }

            _voices = Pick();
        }

        #endregion Constructors

        #region Public Methods

        /// <summary>
        /// Берёт следующую реплику у каждого голоса, после последней начинает сначала
        /// </summary>
        public void NextRound()
        {
            _round++;
            Voices = Pick();
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Выбирает по одной реплике у каждого голоса для текущего круга
        /// </summary>
        /// <returns>Реплики в порядке говорящих</returns>
        IReadOnlyList<VoiceLine> Pick()
        {
            var picked = new List<VoiceLine>();
            foreach (var slot in _slots)
                picked.Add(slot[_round % slot.Count]);

            return picked;
        }

        /// <summary>
        /// Открывает сцену «Играть»
        /// </summary>
        [ICommand]
        void OpenPlay()
        {
            _router.Open(SceneNames.PLAY);
        }

        /// <summary>
        /// Открывает сцену «Об игре»
        /// </summary>
        [ICommand]
        void OpenAboutGame()
        {
            _router.Open(SceneNames.ABOUT_GAME);
        }

        /// <summary>
        /// Открывает сцену «Об авторе»
        /// </summary>
        [ICommand]
        void OpenAuthor()
        {
            _router.Open(SceneNames.ABOUT_AUTHOR);
        }

        /// <summary>
        /// Открывает настройки
        /// </summary>
        [ICommand]
        void OpenSettings()
        {
            _router.Open(SceneNames.SETTINGS);
        }

        /// <summary>
        /// Закрывает игру
        /// </summary>
        [ICommand]
        void Exit()
        {
            _quit.Quit();
        }

        #endregion Private Methods
    }
}
