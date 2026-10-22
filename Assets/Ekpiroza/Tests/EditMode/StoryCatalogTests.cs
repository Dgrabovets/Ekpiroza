using System.Collections.Generic;
using NUnit.Framework;

namespace Ekpiroza
{

/// <summary>
/// Проверяет, что листы меню не цитируют задание по гейм-дизайну
/// </summary>
public sealed class StoryCatalogTests
{
    #region Fields

    /// <summary>
    /// Формулировки из задания по гейм-дизайну, которые нельзя цитировать
    /// </summary>
    static readonly string[] Forbidden =
    {
        "три утра",
        "четыре записи",
        "одно дело",
        "городская группа",
        "переноску груза",
        "жрец, солдат и маг"
    };

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Ни один текст меню не содержит формулировок из папки гейм-дизайна
    /// </summary>
    [Test]
    public void CatalogDoesNotQuoteGameDesignAssignment()
    {
        foreach (var line in AllCopy())
        {
            var lower = line.ToLowerInvariant();
            foreach (var phrase in Forbidden)
                StringAssert.DoesNotContain(phrase, lower);
        }
    }

    /// <summary>
    /// У «Играть» два коротких блока и нет расписания прототипа
    /// </summary>
    [Test]
    public void PlayPageStaysAClosedDoor()
    {
        var page = StoryCatalog.For(MenuScreen.Play);

        Assert.AreEqual("Скоро откроется", page.Title);
        Assert.AreEqual(2, page.Sections.Count);
        Assert.Greater(page.Sections[0].Body.Length, 40);
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Собирает строки главного меню и трёх листов
    /// </summary>
    static IEnumerable<string> AllCopy()
    {
        yield return MainMenuCopy.Paragraph;
        foreach (var note in MainMenuCopy.Notes())
            yield return note;

        foreach (var screen in new[] { MenuScreen.Play, MenuScreen.AboutGame, MenuScreen.AboutAuthor })
        {
            var page = StoryCatalog.For(screen);
            yield return page.Title;
            yield return page.Lead;
            foreach (var section in page.Sections)
            {
                yield return section.Heading;
                yield return section.Body;
            }
        }
    }

    #endregion Private Methods
}
}
