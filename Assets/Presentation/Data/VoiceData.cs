using System;
using UnityEngine;

namespace Ekpiroza
{
    /// <summary>
    /// Реплика внутреннего голоса в ассете содержимого
    /// </summary>
    [Serializable]
    public sealed class VoiceData
    {
        #region Fields

        /// <summary>
        /// Имя голоса
        /// </summary>
        [SerializeField] string _speaker;

        /// <summary>
        /// Слова
        /// </summary>
        [SerializeField, TextArea] string _text;

        /// <summary>
        /// Голос предупреждает об опасности
        /// </summary>
        [SerializeField] bool _isDanger;

        #endregion Fields

        #region Public Methods

        /// <summary>
        /// Собирает реплику для игры
        /// </summary>
        /// <returns>Реплика</returns>
        public VoiceLine ToDomain()
        {
            return new VoiceLine(_speaker, _text, _isDanger);
        }

        #endregion Public Methods
    }
}
