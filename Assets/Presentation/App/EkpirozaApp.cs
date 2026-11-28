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
            VisualElement page = screen == MenuScreenEnum.Main
                ? services.GetRequiredService<MainMenuPage>()
                : screen == MenuScreenEnum.Settings
                    ? services.GetRequiredService<SettingsPage>()
                    : screen == MenuScreenEnum.Play
                        ? services.GetRequiredService<CharacterSelectPage>()
                        : services.GetRequiredService<StoryPage>();

            var panel = new Panel();
            panel.AddToClassList("ekpiroza-panel");
            panel.Add(page);
            rootVisualElement.Add(panel);
        }

        #endregion Public Methods
    }
}
