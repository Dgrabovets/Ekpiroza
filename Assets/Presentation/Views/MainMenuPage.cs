using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine.UIElements;

namespace Ekpiroza
{
    /// <summary>
    /// Главное меню: кнопки слева, справа по кругу сменяются шесть голосов
    /// </summary>
    public sealed class MainMenuPage : PageBase
    {
        #region Constants

        /// <summary>
        /// Пауза перед первым голосом, мс
        /// </summary>
        const int FIRST_VOICE_DELAY = 500;

        /// <summary>
        /// Сколько голоса гаснут перед сменой реплик, мс
        /// </summary>
        const int VOICE_FADE = 2800;

        #endregion Constants

        #region Fields

        /// <summary>
        /// Пауза между появлением голосов для скоростей от медленной до мгновенной, мс
        /// </summary>
        static readonly int[] STAGGERS = { 1200, 800, 450, 0 };

        /// <summary>
        /// Сколько голоса остаются на листе после появления для тех же скоростей, мс
        /// </summary>
        static readonly int[] HOLDS = { 9000, 7000, 4500, 7000 };

        /// <summary>
        /// Пауза между появлением голосов, мс
        /// </summary>
        readonly int _stagger;

        /// <summary>
        /// Сколько голоса остаются на листе после появления, мс
        /// </summary>
        readonly int _hold;

        /// <summary>
        /// Модель экрана
        /// </summary>
        readonly MainMenuViewModel _viewModel;

        /// <summary>
        /// Ячейки голосов на листе
        /// </summary>
        readonly List<VisualElement> _voices = new List<VisualElement>();

        /// <summary>
        /// Разброс пауз у углей
        /// </summary>
        readonly Random _random = new Random();

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Собирает лист главного меню
        /// </summary>
        /// <param name="viewModel">Команды переходов и голоса</param>
        /// <param name="settings">Сохранённый размер текста</param>
        /// <param name="ui">Разметка страниц</param>
        /// <param name="sound">Короткие звуки интерфейса</param>
        public MainMenuPage(MainMenuViewModel viewModel, IGameSettingsService settings, UiTemplatesAsset ui, IUiSound sound)
            : base(ui.MainMenu, sound)
        {
            _viewModel = viewModel;
            var speed = Math.Clamp(settings.Current.VoiceSpeed, 0, STAGGERS.Length - 1);
            _stagger = STAGGERS[speed];
            _hold = HOLDS[speed];
            ApplyLook(settings.Current);
            BuildVoices(ui);
            StartEmbers();
            Bind("PlayButton", () => viewModel.OpenPlayCommand.Execute(null));
            Bind("AboutGameButton", () => viewModel.OpenAboutGameCommand.Execute(null));
            Bind("AboutAuthorButton", () => viewModel.OpenAuthorCommand.Execute(null));
            Bind("SettingsButton", () => viewModel.OpenSettingsCommand.Execute(null));
            Bind("ExitButton", () => viewModel.ExitCommand.Execute(null));

            _viewModel.PropertyChanged += OnChanged;
            RegisterCallback<DetachFromPanelEvent>(_ => _viewModel.PropertyChanged -= OnChanged);
            PlayRound();
        }

        #endregion Constructors

        #region Protected Methods

        /// <inheritdoc cref="PageBase.GoBack"/>
        protected override void GoBack()
        {
            this.Q<Button>("ExitButton").Focus();
        }

        #endregion Protected Methods

        #region Private Methods

        /// <summary>
        /// Кладёт на лист по одной ячейке на каждый голос. Чётные стоят слева, нечётные справа
        /// </summary>
        /// <param name="ui">Разметка страниц</param>
        void BuildVoices(UiTemplatesAsset ui)
        {
            var list = this.Q("Voices");
            for (var i = 0; i < _viewModel.Voices.Count; i++)
            {
                var item = ui.Voice.Instantiate();
                var voice = item.Q("Voice");
                voice.AddToClassList("is-quiet");
                voice.AddToClassList("is-tone-" + i % 6);
                if (i % 2 == 1)
                    voice.AddToClassList("is-right");

                var speaker = item.Q<Label>("Speaker");
                speaker.schedule.Execute(() => speaker.ToggleInClassList("is-dim")).StartingIn(FIRST_VOICE_DELAY + _stagger * 2).Every(2600);
                list.Add(item);
                _voices.Add(voice);
            }

            ApplyVoices();
        }

        /// <summary>
        /// Подставляет в ячейки текущие реплики
        /// </summary>
        void ApplyVoices()
        {
            for (var i = 0; i < _voices.Count && i < _viewModel.Voices.Count; i++)
            {
                _voices[i].Q<Label>("Speaker").text = _viewModel.Voices[i].Speaker.ToUpperInvariant();
                _voices[i].Q<Label>("Text").text = _viewModel.Voices[i].Text;
            }
        }

        /// <summary>
        /// Один круг: голоса по очереди проявляются, держатся, гаснут, и модель берёт следующие реплики
        /// </summary>
        void PlayRound()
        {
            for (var i = 0; i < _voices.Count; i++)
            {
                var voice = _voices[i];
                schedule.Execute(() => voice.RemoveFromClassList("is-quiet")).StartingIn(FIRST_VOICE_DELAY + i * _stagger);
            }

            var visibleFor = FIRST_VOICE_DELAY + _voices.Count * _stagger + _hold;
            schedule.Execute(HideVoices).StartingIn(visibleFor);
            schedule.Execute(() => _viewModel.NextRound()).StartingIn(visibleFor + VOICE_FADE);
        }

        /// <summary>
        /// Гасит все голоса
        /// </summary>
        void HideVoices()
        {
            foreach (var voice in _voices)
                voice.AddToClassList("is-quiet");
        }

        /// <summary>
        /// Когда модель сменила реплики, подставляет их и начинает новый круг
        /// </summary>
        /// <param name="sender">Модель</param>
        /// <param name="args">Имя свойства</param>
        void OnChanged(object sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName != nameof(MainMenuViewModel.Voices))
                return;

            ApplyVoices();
            PlayRound();
        }

        /// <summary>
        /// Запускает угли с разными паузами, чтобы они не поднимались разом
        /// </summary>
        void StartEmbers()
        {
            foreach (var ember in this.Query(className: "ekpiroza-ember").ToList())
            {
                var target = ember;
                target.schedule.Execute(() => Rise(target)).StartingIn(_random.Next(0, 5000));
            }
        }

        /// <summary>
        /// Один подъём угля: зажёгся, поднялся, погас, вернулся вниз
        /// </summary>
        /// <param name="ember">Уголь</param>
        void Rise(VisualElement ember)
        {
            ember.AddToClassList("is-lit");
            ember.schedule.Execute(() => ember.AddToClassList("is-gone")).StartingIn(3200);
            ember.schedule.Execute(() =>
            {
                ember.AddToClassList("is-reset");
                ember.RemoveFromClassList("is-lit");
                ember.RemoveFromClassList("is-gone");
            }).StartingIn(6400);
            ember.schedule.Execute(() => ember.RemoveFromClassList("is-reset")).StartingIn(6450);
            ember.schedule.Execute(() => Rise(ember)).StartingIn(6450 + _random.Next(500, 3500));
        }

        #endregion Private Methods
    }
}
