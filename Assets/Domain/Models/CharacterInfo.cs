using System.Collections.Generic;

namespace Ekpiroza
{
    /// <summary>
    /// Герой, которого можно выбрать
    /// </summary>
    public sealed class CharacterInfo
    {
        #region Constructors

        /// <summary>
        /// Создаёт описание героя
        /// </summary>
        /// <param name="id">Ключ героя, он же имя картинки</param>
        /// <param name="name">Имя в списке</param>
        /// <param name="note">Короткая подпись под именем</param>
        /// <param name="detail">Описание после выбора</param>
        /// <param name="voices">Реплики внутренних голосов</param>
        /// <param name="ledger">Записи листа в первое утро</param>
        public CharacterInfo(string id, string name, string note, string detail, IReadOnlyList<VoiceLine> voices, IReadOnlyList<LedgerEntry> ledger)
        {
            Id = id;
            Name = name;
            Note = note;
            Detail = detail;
            Voices = voices;
            Ledger = ledger;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Ключ героя, он же имя картинки
        /// </summary>
        public string Id { get; }

        /// <summary>
        /// Имя в списке
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Короткая подпись под именем
        /// </summary>
        public string Note { get; }

        /// <summary>
        /// Описание после выбора
        /// </summary>
        public string Detail { get; }

        /// <summary>
        /// Реплики внутренних голосов
        /// </summary>
        public IReadOnlyList<VoiceLine> Voices { get; }

        /// <summary>
        /// Записи листа в первое утро
        /// </summary>
        public IReadOnlyList<LedgerEntry> Ledger { get; }

        #endregion Properties
    }
}
