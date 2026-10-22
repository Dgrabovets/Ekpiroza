using Unity.AppUI.MVVM;
using Unity.AppUI.UI;
using UnityEngine.UIElements;

namespace Ekpiroza
{

/// <summary>
/// Собирает лист текущей сцены
/// </summary>
public sealed class EkpirozaApp : App
{
    #region Public Methods

    /// <summary>
    /// Кладёт лист экрана в корень документа
    /// </summary>
    public override void InitializeComponent()
    {
        base.InitializeComponent();
        var screen = services.GetRequiredService<MenuScreenContext>().Screen;
        VisualElement page = screen == MenuScreen.Main
            ? services.GetRequiredService<MainMenuPage>()
            : screen == MenuScreen.Settings
                ? services.GetRequiredService<SettingsPage>()
                : services.GetRequiredService<StoryPage>();

        var panel = new Panel();
        panel.AddToClassList("ekpiroza-panel");
        panel.style.position = Position.Absolute;
        panel.style.left = 0;
        panel.style.right = 0;
        panel.style.top = 0;
        panel.style.bottom = 0;
        page.style.position = Position.Absolute;
        page.style.left = 0;
        page.style.right = 0;
        page.style.top = 0;
        page.style.bottom = 0;
        panel.Add(page);
        rootVisualElement.Add(panel);
    }

    #endregion Public Methods
}
}
