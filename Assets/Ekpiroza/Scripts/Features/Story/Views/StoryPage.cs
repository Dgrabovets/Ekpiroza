using Unity.AppUI.MVVM;
using UnityEngine;
using UnityEngine.UIElements;

namespace Ekpiroza
{

/// <summary>
/// Лист с текстом об игре, об авторе или о будущей сцене
/// </summary>
public sealed class StoryPage : VisualElement
{
    #region Constructors

    /// <summary>
    /// Собирает лист и кнопку «Назад»
    /// </summary>
    /// <param name="viewModel">Текст и возврат</param>
    /// <param name="settings">Сохранённый размер текста</param>
    public StoryPage(StoryViewModel viewModel, IGameSettingsService settings)
    {
        var sheet = new SheetView(viewModel.Title, viewModel.Lead);
        sheet.UseTextScale(settings.Current.TextScale);
        foreach (var section in viewModel.Sections)
        {
            var heading = new Label(section.Heading);
            heading.AddToClassList("ekpiroza-index-label");
            sheet.Index.Add(heading);

            var blockHeading = new Label(section.Heading);
            blockHeading.AddToClassList("ekpiroza-heading");
            var body = new Label(section.Body);
            body.AddToClassList("ekpiroza-copy");
            sheet.Content.Add(blockHeading);
            sheet.Content.Add(body);
        }

        sheet.Actions.Add(SheetView.FlatButton("Назад", () => viewModel.GoBackCommand.Execute(null)));
        Add(sheet);
        RegisterCallback<AttachToPanelEvent>(_ => BindEscape(viewModel));
    }

    #endregion Constructors

    #region Private Methods

    /// <summary>
    /// Возврат по Escape
    /// </summary>
    /// <param name="viewModel">Команда возврата</param>
    void BindEscape(StoryViewModel viewModel)
    {
        panel.visualTree.RegisterCallback<KeyDownEvent>(evt =>
        {
            if (evt.keyCode != KeyCode.Escape)
                return;

            viewModel.GoBackCommand.Execute(null);
            evt.StopPropagation();
        }, TrickleDown.TrickleDown);
    }

    #endregion Private Methods
}
}
