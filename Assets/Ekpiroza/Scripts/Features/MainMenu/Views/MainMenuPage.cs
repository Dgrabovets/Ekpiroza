using Unity.AppUI.MVVM;
using UnityEngine.UIElements;

namespace Ekpiroza
{

/// <summary>
/// Главное меню: кнопки слева и короткий текст справа
/// </summary>
public sealed class MainMenuPage : VisualElement
{
    #region Constructors

    /// <summary>
    /// Собирает лист главного меню
    /// </summary>
    /// <param name="viewModel">Команды переходов</param>
    /// <param name="settings">Сохранённый размер текста</param>
    public MainMenuPage(MainMenuViewModel viewModel, IGameSettingsService settings)
    {
        var sheet = new SheetView("Экпироза", "Город будет захвачен");
        sheet.UseTextScale(settings.Current.TextScale);
        sheet.Index.Add(SheetView.FlatButton("Играть", () => viewModel.OpenPlayCommand.Execute(null)));
        sheet.Index.Add(SheetView.FlatButton("Об игре", () => viewModel.OpenAboutGameCommand.Execute(null)));
        sheet.Index.Add(SheetView.FlatButton("Об авторе", () => viewModel.OpenAuthorCommand.Execute(null)));
        sheet.Index.Add(SheetView.FlatButton("Настройки", () => viewModel.OpenSettingsCommand.Execute(null)));

        var copy = new Label(MainMenuCopy.Paragraph);
        copy.AddToClassList("ekpiroza-copy");
        sheet.Content.Add(copy);
        sheet.PlayNotes(MainMenuCopy.Notes());
        Add(sheet);
    }

    #endregion Constructors
}
}
