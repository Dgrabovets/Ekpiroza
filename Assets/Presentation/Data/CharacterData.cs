using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ekpiroza
{
    /// <summary>
    /// Герой в ассете содержимого
    /// </summary>
    [Serializable]
    public sealed class CharacterData
    {
        #region Fields

        /// <summary>
        /// Ключ героя, он же имя картинки портрета
        /// </summary>
        [SerializeField] string _id;

        /// <summary>
        /// Имя в списке
        /// </summary>
        [SerializeField] string _name;

        /// <summary>
        /// Короткая подпись под именем
        /// </summary>
        [SerializeField] string _note;

        /// <summary>
        /// Описание после выбора
        /// </summary>
        [SerializeField, TextArea(3, 8)] string _detail;

        /// <summary>
        /// Реплики внутренних голосов
        /// </summary>
        [SerializeField] List<VoiceData> _voices = new List<VoiceData>();

        /// <summary>
        /// Записи листа в первое утро
        /// </summary>
        [SerializeField] List<LedgerData> _ledger = new List<LedgerData>();

        #endregion Fields

        #region Public Methods

        /// <summary>
        /// Собирает героя для игры
        /// </summary>
        /// <returns>Герой</returns>
        public CharacterInfo ToDomain()
        {
            return new CharacterInfo(_id, _name, _note, _detail, _voices.Select(voice => voice.ToDomain()).ToList(), _ledger.Select(entry => entry.ToDomain()).ToList());
        }

        #endregion Public Methods
    }
}
