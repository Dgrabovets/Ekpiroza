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
    [SerializeField] MenuScreen _screen;

    #endregion Fields

    #region Protected Methods

    /// <summary>
    /// Регистрирует хранилище настроек, переходы и страницы
    /// </summary>
    /// <param name="appBuilder">Сборщик приложения</param>
    protected override void OnConfiguringApp(AppBuilder appBuilder)
    {
        MenuBackdrop.Ensure();
        base.OnConfiguringApp(appBuilder);
        appBuilder.services.AddSingleton(new MenuScreenContext(_screen));
        appBuilder.services.AddSingleton<ISceneRouter, SceneRouter>();
        appBuilder.services.AddSingleton<IGameSettingsService, GameSettingsService>();
        appBuilder.services.AddTransient<MainMenuViewModel>();
        appBuilder.services.AddTransient<StoryViewModel>();
        appBuilder.services.AddTransient<SettingsViewModel>();
        appBuilder.services.AddTransient<MainMenuPage>();
        appBuilder.services.AddTransient<StoryPage>();
        appBuilder.services.AddTransient<SettingsPage>();
    }

    #endregion Protected Methods
}
}
