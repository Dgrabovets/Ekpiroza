using System;
using UnityEngine;

namespace Ekpiroza
{
    /// <summary>
    /// Плавный переход между сценами: листы гаснут, пока грузится следующая сцена
    /// </summary>
    public static class SceneTransition
    {
        #region Constants

        /// <summary>
        /// Сколько секунд лист проявляется и гаснет
        /// </summary>
        public const float FADE_SECONDS = 0.2f;

        #endregion Constants

        #region Events

        /// <summary>
        /// Переход начался, листы должны погаснуть
        /// </summary>
        public static event Action Leaving;

        #endregion Events

        #region Public Methods

        /// <summary>
        /// Сбрасывает подписчиков при входе в Play без перезагрузки домена
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset()
        {
            Leaving = null;
        }

        /// <summary>
        /// Сообщает листам, что пора гаснуть
        /// </summary>
        public static void Begin()
        {
            Leaving?.Invoke();
        }

        #endregion Public Methods
    }
}
