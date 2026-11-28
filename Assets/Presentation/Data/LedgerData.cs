using System;
using UnityEngine;

namespace Ekpiroza
{
    /// <summary>
    /// Запись на листе в ассете содержимого
    /// </summary>
    [Serializable]
    public sealed class LedgerData
    {
        #region Fields

        /// <summary>
        /// Название записи
        /// </summary>
        [SerializeField] string _label;

        /// <summary>
        /// Что в ней написано
        /// </summary>
        [SerializeField, TextArea] string _value;

        /// <summary>
        /// Запись переписали после прошлого утра
        /// </summary>
        [SerializeField] bool _isChanged;

        #endregion Fields

        #region Public Methods

        /// <summary>
        /// Собирает запись для игры
        /// </summary>
        /// <returns>Запись</returns>
        public LedgerEntry ToDomain()
        {
            return new LedgerEntry(_label, _value, _isChanged);
        }

        #endregion Public Methods
    }
}
