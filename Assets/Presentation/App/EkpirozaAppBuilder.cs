using Unity.AppUI.MVVM;
using UnityEngine;

namespace Ekpiroza
{
    /// <summary>
    /// Регистрирует сервисы меню и поднимает приложение UI Toolkit
    /// </summary>
    public sealed class EkpirozaAppBuilder : UIToolkitAppBuilder<EkpirozaApp>
    {
        #region Fields

        /// <summary>
        /// Экран, который открывает эта сцена
        /// </summary>
        [SerializeField] MenuScreenEnum _screen;

        /// <summary>
        /// Короткие звуки интерфейса и треки музыки
        /// </summary>
        [SerializeField] UiSoundsAsset _sounds;

        /// <summary>
        /// Разметка страниц
        /// </summary>
        [SerializeField] UiTemplatesAsset _ui;

        /// <summary>
        /// Герои на выбор
        /// </summary>
        [SerializeField] CharacterRosterAsset _characters;

        /// <summary>
        /// Тексты меню и листов
        /// </summary>
        [SerializeField] MenuContentAsset _menuContent;

        #endregion Fields

        #region Protected Methods

        /// <summary>
        /// Регистрирует хранилище настроек, переходы и страницы
        /// </summary>
        /// <param name="appBuilder">Сборщик приложения</param>
        protected override void OnConfiguringApp(AppBuilder appBuilder)
        {
            MenuBackdrop.Ensure(_sounds);
            base.OnConfiguringApp(appBuilder);
            appBuilder.services.AddSingleton(new MenuScreenContext(_screen));
            appBuilder.services.AddSingleton<IUiSound>(MenuBackdrop.Instance);
            appBuilder.services.AddSingleton<ICharacterRoster>(_characters);
            appBuilder.services.AddSingleton<IMenuContent>(_menuContent);
            appBuilder.services.AddSingleton(_ui);
            appBuilder.services.AddSingleton<IAppQuit, AppQuit>();
            appBuilder.services.AddSingleton<ISceneRouter, SceneRouter>();
            appBuilder.services.AddSingleton<IGameSettingsService, GameSettingsService>();
            appBuilder.services.AddTransient<MainMenuViewModel>();
            appBuilder.services.AddTransient<StoryViewModel>();
            appBuilder.services.AddTransient<SettingsViewModel>();
            appBuilder.services.AddTransient<CharacterSelectViewModel>();
            appBuilder.services.AddTransient<MainMenuPage>();
            appBuilder.services.AddTransient<StoryPage>();
            appBuilder.services.AddTransient<SettingsPage>();
            appBuilder.services.AddTransient<CharacterSelectPage>();
        }

        #endregion Protected Methods
    }
}
