using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor;

namespace Ekpiroza
{
    /// <summary>
    /// Проверяет тексты и героев в ассетах: они заполнены и не цитируют задание по гейм-дизайну
    /// </summary>
    public sealed class ContentTests
    {
        #region Fields

        /// <summary>
        /// Путь ассета героев
        /// </summary>
        const string ROSTER_PATH = "Assets/Content/CharacterRoster.asset";

        /// <summary>
        /// Путь ассета текстов меню
        /// </summary>
        const string MENU_CONTENT_PATH = "Assets/Content/MenuContent.asset";

        /// <summary>
        /// Формулировки из задания по гейм-дизайну, которые нельзя цитировать
        /// </summary>
        static readonly string[] FORBIDDEN =
        {
            "три утра",
            "четыре записи",
            "одно дело",
            "городская группа",
            "переноску груза",
            "жрец, солдат и маг",
            "кем он был до этих дней",
            "из чужих разговоров",
            "обычный раб хозяина",
            "пропускают"
        };

        #endregion Fields

        #region Public Methods

        /// <summary>
        /// Ни один текст в ассетах не содержит формулировок из папки гейм-дизайна
        /// </summary>
        [Test]
        public void ContentDoesNotQuoteGameDesignAssignment()
        {
            var lines = new List<string>(AllCopy());
            Assert.Greater(lines.Count, 20);
            foreach (var line in lines)
            {
                var lower = line.ToLowerInvariant();
                foreach (var phrase in FORBIDDEN)
                    StringAssert.DoesNotContain(phrase, lower);
            }
        }

        /// <summary>
        /// В ассете три героя с разными ключами, голосами и записями
        /// </summary>
        [Test]
        public void RosterHasThreeDistinctCharacters()
        {
            var all = AssetDatabase.LoadAssetAtPath<CharacterRosterAsset>(ROSTER_PATH).All();

            Assert.AreEqual(3, all.Count);
            var ids = new HashSet<string>();
            foreach (var character in all)
            {
                Assert.IsTrue(ids.Add(character.Id));
                Assert.IsNotEmpty(character.Name);
                Assert.IsNotEmpty(character.Detail);
                Assert.Greater(character.Voices.Count, 0);
                Assert.Greater(character.Ledger.Count, 0);
            }
        }

        /// <summary>
        /// У каждого вида звука интерфейса назначен клип
        /// </summary>
        [Test]
        public void EveryUiSoundHasAClip()
        {
            var sounds = AssetDatabase.LoadAssetAtPath<UiSoundsAsset>("Assets/Content/UiSounds.asset");

            Assert.IsNotNull(sounds);
            foreach (UiSoundEnum kind in System.Enum.GetValues(typeof(UiSoundEnum)))
                Assert.IsNotNull(sounds.Clip(kind), kind.ToString());
        }

        /// <summary>
        /// Назначены все три трека музыки
        /// </summary>
        [Test]
        public void EveryMusicTrackIsAssigned()
        {
            var sounds = AssetDatabase.LoadAssetAtPath<UiSoundsAsset>("Assets/Content/UiSounds.asset");

            for (var i = 0; i < 3; i++)
                Assert.IsNotNull(sounds.Track(i), "track " + i);
        }

        /// <summary>
        /// У «Об игре» и «Об авторе» есть блоки, у меню есть голоса
        /// </summary>
        [Test]
        public void MenuContentHasPagesAndVoices()
        {
            var content = AssetDatabase.LoadAssetAtPath<MenuContentAsset>(MENU_CONTENT_PATH);

            Assert.Greater(content.Voices.Count, 1);
            Assert.Greater(content.For(MenuScreenEnum.AboutGame).Sections.Count, 1);
            Assert.Greater(content.For(MenuScreenEnum.AboutAuthor).Sections.Count, 1);
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Собирает строки меню, героев и двух листов из ассетов
        /// </summary>
        static IEnumerable<string> AllCopy()
        {
            var content = AssetDatabase.LoadAssetAtPath<MenuContentAsset>(MENU_CONTENT_PATH);
            foreach (var voice in content.Voices)
                yield return voice.Text;

            foreach (var screen in new[] { MenuScreenEnum.AboutGame, MenuScreenEnum.AboutAuthor })
            {
                var page = content.For(screen);
                yield return page.Title;
                yield return page.Lead;
                foreach (var section in page.Sections)
                {
                    yield return section.Heading;
                    yield return section.Body;
                }
            }

            foreach (var character in AssetDatabase.LoadAssetAtPath<CharacterRosterAsset>(ROSTER_PATH).All())
            {
                yield return character.Name;
                yield return character.Note;
                yield return character.Detail;
                foreach (var voice in character.Voices)
                    yield return voice.Text;

                foreach (var entry in character.Ledger)
                {
                    yield return entry.Label;
                    yield return entry.Value;
                }
            }
        }

        #endregion Private Methods
    }
}
