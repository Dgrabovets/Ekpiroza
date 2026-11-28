using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Ekpiroza
{
    /// <summary>
    /// Проверяет, что разметка страниц подключена и страницы собираются из неё без ошибок
    /// </summary>
    public sealed class UiTemplatesTests
    {
        #region Nested Types

        /// <summary>
        /// Герои в памяти
        /// </summary>
        sealed class FakeRoster : ICharacterRoster
        {
            /// <inheritdoc cref="ICharacterRoster.All"/>
            public IReadOnlyList<CharacterInfo> All()
            {
                var voices = new[] { new VoiceLine("Голос", "Слова", true) };
                var ledger = new[] { new LedgerEntry("Запись", "Значение", true) };
                return new[]
                {
                    new CharacterInfo("slave", "Раб", "Подпись", "Описание", voices, ledger),
                    new CharacterInfo("priest", "Жрец", "Подпись", "Описание", voices, ledger)
                };
            }
        }

        #endregion Nested Types

        #region Constants

        /// <summary>
        /// Путь ассета с разметкой страниц
        /// </summary>
        const string TEMPLATES_PATH = "Assets/Content/UiTemplates.asset";

        #endregion Constants

        #region Public Methods

        /// <summary>
        /// В каждом шаблоне есть все элементы, которые ищет код
        /// </summary>
        [Test]
        public void TemplatesContainEveryElementTheCodeLooksUp()
        {
            var ui = Load();

            Check(ui.MainMenu, "Root", "Title", "Voices", "Embers", "PlayButton", "AboutGameButton", "AboutAuthorButton", "SettingsButton", "ExitButton");
            Check(ui.Story, "Root", "Title", "Lead", "Content", "BackButton");
            Check(ui.CharacterSelect, "Root", "CardList", "Detail", "DetailName", "DetailText", "Voices", "Ledger", "MenuButton", "NextButton");
            Check(ui.Settings, "Root", "ScreenTab", "SoundTab", "TextTab", "ScreenSection", "SoundSection", "TextSection", "Modes", "Resolutions", "MasterSlider", "MasterPercent", "MusicRow", "MusicSlider", "MusicPercent", "EffectsSlider", "EffectsPercent", "TextScale", "Brightness", "ReduceMotion", "MusicTrackBlock", "MusicTrack", "UiSounds", "VoiceSpeed", "HighContrast", "PlainFont", "Confirm", "ConfirmSeconds", "ConfirmLine", "KeepButton", "RevertButton", "ResetButton", "ApplyButton", "BackButton");
            Check(ui.CharacterCard, "Card", "Portrait", "Name", "Note");
            Check(ui.Voice, "Voice", "Bar", "Speaker", "Text");
            Check(ui.LedgerRow, "Row", "Label", "Value");
            Check(ui.StoryBlock, "Block", "Heading", "Body");
            LogAssert.NoUnexpectedReceived();
        }

        /// <summary>
        /// Все четыре страницы собираются из разметки без ошибок
        /// </summary>
        [Test]
        public void PagesBuildFromTemplates()
        {
            var ui = Load();
            var router = new FakeRouter();
            var sound = new FakeSound();
            var settings = new FakeSettings();
            var content = new FakeContent();

            var menu = new MainMenuPage(new MainMenuViewModel(router, content, new FakeQuit()), settings, ui, sound);
            var about = new StoryPage(new StoryViewModel(new MenuScreenContext(MenuScreenEnum.AboutGame), router, content), settings, ui, sound);
            var choice = new CharacterSelectPage(new CharacterSelectViewModel(router, new FakeRoster()), settings, ui, sound);
            var options = new SettingsPage(new SettingsViewModel(settings, router, sound), ui, sound);

            Assert.AreEqual(2, menu.Q("Voices").childCount);
            Assert.AreEqual("Заголовок", about.Q<Label>("Title").text);
            Assert.AreEqual(1, about.Q<ScrollView>("Content").contentContainer.childCount);
            Assert.AreEqual(2, choice.Q("CardList").childCount);
            Assert.IsNotNull(options.Q<Button>("ApplyButton"));
            LogAssert.NoUnexpectedReceived();
        }

        /// <summary>
        /// Выбор героя включает его карточку и описание, а «Далее» остаётся неактивной
        /// </summary>
        [Test]
        public void SelectingCharacterShowsDetailAndKeepsNextDisabled()
        {
            var ui = Load();
            var viewModel = new CharacterSelectViewModel(new FakeRouter(), new FakeRoster());
            var page = new CharacterSelectPage(viewModel, new FakeSettings(), ui, new FakeSound());

            Assert.IsTrue(page.Q("Detail").ClassListContains("is-empty"));
            viewModel.SelectCharacter(1);

            Assert.IsFalse(page.Q("Detail").ClassListContains("is-empty"));
            Assert.AreEqual("Жрец", page.Q<Label>("DetailName").text);
            Assert.AreEqual(1, page.Q("Voices").childCount);
            Assert.IsFalse(page.Q<Button>("NextButton").enabledSelf);
            var cards = page.Query<Button>("Card").ToList();
            Assert.IsFalse(cards[0].ClassListContains("is-selected"));
            Assert.IsTrue(cards[1].ClassListContains("is-selected"));
            Assert.IsFalse(cards[1].enabledSelf);
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Читает ассет с разметкой страниц
        /// </summary>
        /// <returns>Ассет разметки</returns>
        static UiTemplatesAsset Load()
        {
            var ui = AssetDatabase.LoadAssetAtPath<UiTemplatesAsset>(TEMPLATES_PATH);
            Assert.IsNotNull(ui, TEMPLATES_PATH);
            return ui;
        }

        /// <summary>
        /// Проверяет, что в шаблоне есть элементы с такими именами
        /// </summary>
        /// <param name="tree">Шаблон</param>
        /// <param name="names">Имена элементов</param>
        static void Check(VisualTreeAsset tree, params string[] names)
        {
            Assert.IsNotNull(tree);
            var host = new VisualElement();
            tree.CloneTree(host);
            foreach (var name in names)
                Assert.IsNotNull(host.Q(name), name);
        }

        #endregion Private Methods
    }
}
