using NUnit.Framework;
using System.Collections.Generic;

namespace Ekpiroza
{
    /// <summary>
    /// Проверяет выбор героя и экран выбора без сцены
    /// </summary>
    public sealed class CharacterSelectionTests
    {
        #region Nested Types

        /// <summary>
        /// Запоминает, какую сцену попросили открыть
        /// </summary>
        sealed class FakeRouter : ISceneRouter
        {
            /// <summary>
            /// Последняя открытая сцена
            /// </summary>
            public string Opened { get; private set; }

            /// <summary>
            /// Запоминает имя сцены
            /// </summary>
            /// <param name="sceneName">Имя сцены</param>
            public void Open(string sceneName)
            {
                Opened = sceneName;
            }
        }

        /// <summary>
        /// Три героя без обращения к ассетам
        /// </summary>
        sealed class FakeRoster : ICharacterRoster
        {
            /// <inheritdoc cref="ICharacterRoster.All"/>
            public IReadOnlyList<CharacterInfo> All()
            {
                var voices = new[] { new VoiceLine("Голос", "Слова") };
                var ledger = new[] { new LedgerEntry("Запись", "Значение") };
                return new[]
                {
                    new CharacterInfo("slave", "Раб", "Подпись", "Описание", voices, ledger),
                    new CharacterInfo("priest", "Жрец", "Подпись", "Описание", voices, ledger),
                    new CharacterInfo("soldier", "Солдат", "Подпись", "Описание", voices, ledger)
                };
            }
        }

        #endregion Nested Types

        #region Public Methods

        /// <summary>
        /// Сначала никто не выбран и «Далее» неактивна
        /// </summary>
        [Test]
        public void NothingSelectedAtStart()
        {
            var selection = new CharacterSelection(3);

            Assert.AreEqual(CharacterSelection.NONE, selection.Selected);
            Assert.IsFalse(selection.CanGoNext);
        }

        /// <summary>
        /// Новый выбор снимает прежний
        /// </summary>
        [Test]
        public void SelectingAnotherReleasesThePrevious()
        {
            var selection = new CharacterSelection(3);

            Assert.IsTrue(selection.Select(0));
            Assert.IsTrue(selection.Select(2));

            Assert.IsFalse(selection.IsSelected(0));
            Assert.IsTrue(selection.IsSelected(2));
        }

        /// <summary>
        /// Повторный и несуществующий выбор ничего не меняет
        /// </summary>
        [Test]
        public void RepeatedOrInvalidSelectionChangesNothing()
        {
            var selection = new CharacterSelection(3);
            selection.Select(1);

            Assert.IsFalse(selection.Select(1));
            Assert.IsFalse(selection.Select(-1));
            Assert.IsFalse(selection.Select(3));
            Assert.AreEqual(1, selection.Selected);
        }

        /// <summary>
        /// «Далее» остаётся неактивной после выбора, пока нет следующей сцены
        /// </summary>
        [Test]
        public void NextStaysDisabledEvenAfterSelection()
        {
            var selection = new CharacterSelection(3);
            selection.Select(0);

            Assert.IsFalse(selection.CanGoNext);
        }

        /// <summary>
        /// Модель сообщает об изменении выбора и отдаёт выбранного героя
        /// </summary>
        [Test]
        public void ViewModelRaisesChangeAndExposesCurrent()
        {
            var viewModel = new CharacterSelectViewModel(new FakeRouter(), new FakeRoster());
            var changed = new List<string>();
            viewModel.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

            Assert.IsNull(viewModel.Current);
            viewModel.SelectCharacter(1);

            Assert.AreEqual(1, viewModel.SelectedIndex);
            Assert.AreEqual("priest", viewModel.Current.Id);
            Assert.Contains(nameof(CharacterSelectViewModel.SelectedIndex), changed);
            Assert.IsFalse(viewModel.CanGoNext);
        }

        /// <summary>
        /// «В меню» открывает главное меню
        /// </summary>
        [Test]
        public void GoBackOpensMainMenu()
        {
            var router = new FakeRouter();
            var viewModel = new CharacterSelectViewModel(router, new FakeRoster());

            viewModel.GoBackCommand.Execute(null);

            Assert.AreEqual(SceneNames.MAIN_MENU, router.Opened);
        }

        /// <summary>
        /// В каталоге три героя с разными ключами и текстами
        /// </summary>
        [Test]
        public void CatalogHasThreeDistinctCharacters()
        {
            var all = new FakeRoster().All();

            Assert.AreEqual(3, all.Count);
            var ids = new HashSet<string>();
            foreach (var character in all)
            {
                Assert.IsTrue(ids.Add(character.Id));
                Assert.IsNotEmpty(character.Name);
                Assert.IsNotEmpty(character.Detail);
                Assert.Greater(character.Ledger.Count, 0);
            }
        }

        #endregion Public Methods
    }
}
