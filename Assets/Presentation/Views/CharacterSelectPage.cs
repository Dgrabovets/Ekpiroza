using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine.UIElements;

namespace Ekpiroza
{
    /// <summary>
    /// Лист выбора героя: слева карточки, справа описание выбранного
    /// </summary>
    public sealed class CharacterSelectPage : PageBase
    {
        #region Fields

        /// <summary>
        /// Модель экрана
        /// </summary>
        readonly CharacterSelectViewModel _viewModel;

        /// <summary>
        /// Разметка частей страницы
        /// </summary>
        readonly UiTemplatesAsset _ui;

        /// <summary>
        /// Карточки героев
        /// </summary>
        readonly List<Button> _cards = new List<Button>();

        /// <summary>
        /// Кнопка «Далее»
        /// </summary>
        readonly Button _next;

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Собирает лист выбора
        /// </summary>
        /// <param name="viewModel">Выбор и команды</param>
        /// <param name="settings">Сохранённый размер текста</param>
        /// <param name="ui">Разметка страниц</param>
        /// <param name="sound">Короткие звуки интерфейса</param>
        public CharacterSelectPage(CharacterSelectViewModel viewModel, IGameSettingsService settings, UiTemplatesAsset ui, IUiSound sound)
            : base(ui.CharacterSelect, sound)
        {
            _viewModel = viewModel;
            _ui = ui;
            ApplyLook(settings.Current);

            var list = this.Q("CardList");
            for (var i = 0; i < viewModel.Characters.Count; i++)
            {
                var index = i;
                var character = viewModel.Characters[i];
                var container = ui.CharacterCard.Instantiate();
                var card = container.Q<Button>("Card");
                card.Q("Portrait").AddToClassList("is-" + character.Id);
                card.Q<Label>("Name").text = character.Name;
                card.Q<Label>("Note").text = character.Note;
                card.clicked += () =>
                {
                    sound.Play(UiSoundEnum.Select);
                    _viewModel.SelectCharacter(index);
                };
                _cards.Add(card);
                list.Add(container);
            }

            _next = this.Q<Button>("NextButton");
            Bind("MenuButton", GoBack, UiSoundEnum.Back);
            Bind("NextButton", () => _viewModel.NextCommand.Execute(null));
            _viewModel.PropertyChanged += OnChanged;
            RegisterCallback<DetachFromPanelEvent>(_ => _viewModel.PropertyChanged -= OnChanged);
            Refresh();
        }

        #endregion Constructors

        #region Protected Methods

        /// <inheritdoc cref="PageBase.GoBack"/>
        protected override void GoBack()
        {
            _viewModel.GoBackCommand.Execute(null);
        }

        #endregion Protected Methods

        #region Private Methods

        /// <summary>
        /// Обновляет карточки и кнопку, когда модель изменилась
        /// </summary>
        /// <param name="sender">Модель</param>
        /// <param name="e">Какое свойство изменилось</param>
        void OnChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(CharacterSelectViewModel.SelectedIndex))
                Refresh();
        }

        /// <summary>
        /// Ставит состояние карточек, кнопки «Далее» и описание
        /// </summary>
        void Refresh()
        {
            for (var i = 0; i < _cards.Count; i++)
            {
                var selected = i == _viewModel.SelectedIndex;
                _cards[i].EnableInClassList("is-selected", selected);
                _cards[i].SetEnabled(!selected);
            }

            _next.SetEnabled(_viewModel.CanGoNext);
            var detail = this.Q("Detail");
            var current = _viewModel.Current;
            detail.EnableInClassList("is-empty", current == null);
            if (current == null)
                return;

            this.Q<Label>("DetailName").text = current.Name;
            this.Q<Label>("DetailText").text = current.Detail;
            var voices = this.Q("Voices");
            voices.Clear();
            foreach (var voice in current.Voices)
            {
                var item = _ui.Voice.Instantiate();
                item.Q("Voice").EnableInClassList("is-danger", voice.IsDanger);
                item.Q<Label>("Speaker").text = voice.Speaker.ToUpperInvariant();
                item.Q<Label>("Text").text = voice.Text;
                voices.Add(item);
            }

            var ledger = this.Q("Ledger");
            ledger.Clear();
            for (var i = 0; i < current.Ledger.Count; i++)
            {
                var entry = current.Ledger[i];
                var row = _ui.LedgerRow.Instantiate();
                var element = row.Q("Row");
                element.EnableInClassList("is-last", i == current.Ledger.Count - 1);
                element.EnableInClassList("is-changed", entry.IsChanged);
                row.Q<Label>("Label").text = entry.Label;
                row.Q<Label>("Value").text = entry.Value;
                ledger.Add(row);
            }
        }

        #endregion Private Methods
    }
}
