using UnityEngine;
using UnityEngine.UIElements;

namespace Ekpiroza
{
    /// <summary>
    /// Разметка страниц и их частей. Все шаблоны UXML собраны в одном месте
    /// </summary>
    [CreateAssetMenu(menuName = "Ekpiroza/Ui Templates", fileName = "UiTemplates")]
    public sealed class UiTemplatesAsset : ScriptableObject
    {
        #region Fields

        /// <summary>
        /// Главное меню
        /// </summary>
        [SerializeField] VisualTreeAsset _mainMenu;

        /// <summary>
        /// Лист «Об игре» и «Об авторе»
        /// </summary>
        [SerializeField] VisualTreeAsset _story;

        /// <summary>
        /// Настройки
        /// </summary>
        [SerializeField] VisualTreeAsset _settings;

        /// <summary>
        /// Выбор героя
        /// </summary>
        [SerializeField] VisualTreeAsset _characterSelect;

        /// <summary>
        /// Карточка героя
        /// </summary>
        [SerializeField] VisualTreeAsset _characterCard;

        /// <summary>
        /// Реплика внутреннего голоса
        /// </summary>
        [SerializeField] VisualTreeAsset _voice;

        /// <summary>
        /// Строка записи на листе
        /// </summary>
        [SerializeField] VisualTreeAsset _ledgerRow;

        /// <summary>
        /// Блок текста на листе
        /// </summary>
        [SerializeField] VisualTreeAsset _storyBlock;

        #endregion Fields

        #region Properties

        /// <summary>
        /// Главное меню
        /// </summary>
        public VisualTreeAsset MainMenu => _mainMenu;

        /// <summary>
        /// Лист «Об игре» и «Об авторе»
        /// </summary>
        public VisualTreeAsset Story => _story;

        /// <summary>
        /// Настройки
        /// </summary>
        public VisualTreeAsset Settings => _settings;

        /// <summary>
        /// Выбор героя
        /// </summary>
        public VisualTreeAsset CharacterSelect => _characterSelect;

        /// <summary>
        /// Карточка героя
        /// </summary>
        public VisualTreeAsset CharacterCard => _characterCard;

        /// <summary>
        /// Реплика внутреннего голоса
        /// </summary>
        public VisualTreeAsset Voice => _voice;

        /// <summary>
        /// Строка записи на листе
        /// </summary>
        public VisualTreeAsset LedgerRow => _ledgerRow;

        /// <summary>
        /// Блок текста на листе
        /// </summary>
        public VisualTreeAsset StoryBlock => _storyBlock;

        #endregion Properties
    }
}
