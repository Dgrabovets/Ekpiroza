using UnityEngine.SceneManagement;

namespace Ekpiroza
{

/// <summary>
/// Переход между сценами через загрузку Unity
/// </summary>
public sealed class SceneRouter : ISceneRouter
{
    /// <inheritdoc cref="ISceneRouter.Open"/>
    public void Open(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
}
