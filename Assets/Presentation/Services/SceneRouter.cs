using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ekpiroza
{
    /// <summary>
    /// Переход между сценами: лист гаснет, сцена грузится в фоне и включается, когда готова
    /// </summary>
    public sealed class SceneRouter : ISceneRouter
    {
        #region Fields

        /// <summary>
        /// Переход уже идёт
        /// </summary>
        static bool _busy;

        #endregion Fields

        #region Public Methods

        /// <summary>
        /// Снимает признак перехода при входе в Play без перезагрузки домена
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset()
        {
            _busy = false;
        }

        /// <inheritdoc cref="ISceneRouter.Open"/>
        public void Open(string sceneName)
        {
            if (_busy)
                return;

            if (MenuBackdrop.Instance == null)
            {
                SceneManager.LoadScene(sceneName);
                return;
            }

            _busy = true;
            MenuBackdrop.Instance.StartCoroutine(Load(sceneName));
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Гасит лист, грузит сцену без остановки кадров и включает её после затухания
        /// </summary>
        /// <param name="sceneName">Имя сцены</param>
        static IEnumerator Load(string sceneName)
        {
            try
            {
                var operation = SceneManager.LoadSceneAsync(sceneName);
                if (operation == null)
                {
                    Debug.LogError("Сцена не найдена в Build Settings: " + sceneName);
                    yield break;
                }

                SceneTransition.Begin();
                operation.allowSceneActivation = false;
                var until = Time.unscaledTime + SceneTransition.FADE_SECONDS;
                while (Time.unscaledTime < until || operation.progress < 0.9f)
                    yield return null;

                operation.allowSceneActivation = true;
                yield return operation;
            }
            finally
            {
                _busy = false;
            }
        }

        #endregion Private Methods
    }
}
