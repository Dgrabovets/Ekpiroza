using Unity.AppUI.MVVM;

namespace Ekpiroza
{

/// <summary>
/// Команды главного меню
/// </summary>
[ObservableObject]
public partial class MainMenuViewModel
{
    #region Fields

    /// <summary>
    /// Переход между сценами
    /// </summary>
    readonly ISceneRouter _router;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Создаёт команды переходов
    /// </summary>
    /// <param name="router">Переход между сценами</param>
    public MainMenuViewModel(ISceneRouter router)
    {
        _router = router;
    }

    #endregion Constructors

    #region Private Methods

    /// <summary>
    /// Открывает сцену «Играть»
    /// </summary>
    [ICommand]
    void OpenPlay()
    {
        _router.Open(SceneNames.Play);
    }

    /// <summary>
    /// Открывает сцену «Об игре»
    /// </summary>
    [ICommand]
    void OpenAboutGame()
    {
        _router.Open(SceneNames.AboutGame);
    }

    /// <summary>
    /// Открывает сцену «Об авторе»
    /// </summary>
    [ICommand]
    void OpenAuthor()
    {
        _router.Open(SceneNames.AboutAuthor);
    }

    /// <summary>
    /// Открывает настройки
    /// </summary>
    [ICommand]
    void OpenSettings()
    {
        _router.Open(SceneNames.Settings);
    }

    #endregion Private Methods
}
}
