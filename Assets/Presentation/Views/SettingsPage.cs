using System;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.AppUI.Core;
using UnityEngine;
using UnityEngine.UIElements;
using RadioGroup = Unity.AppUI.UI.RadioGroup;
using SliderFloat = Unity.AppUI.UI.SliderFloat;

namespace Ekpiroza
{
    /// <summary>
    /// Лист настроек: разделы слева, значения справа
    /// </summary>
    public sealed class SettingsPage : PageBase
    {
        #region Fields

        /// <summary>
        /// Модель экрана
        /// </summary>
        readonly SettingsViewModel _viewModel;

        /// <summary>
        /// Кнопки разделов по ключам
        /// </summary>
        readonly Dictionary<string, Button> _tabs = new Dictionary<string, Button>();

        /// <summary>
        /// Поля разделов по ключам
        /// </summary>
        readonly Dictionary<string, VisualElement> _sections = new Dictionary<string, VisualElement>();

        /// <summary>
        /// Кнопка «Применить»
        /// </summary>
        readonly Button _apply;

        /// <summary>
        /// Полоса подтверждения режима
        /// </summary>
        readonly VisualElement _confirm;

        /// <summary>
        /// Секунды до возврата прежнего режима
        /// </summary>
        readonly Label _confirmSeconds;

        /// <summary>
        /// Переключатель режима окна
        /// </summary>
        readonly RadioGroup _modes;

        /// <summary>
        /// Список разрешений
        /// </summary>
        readonly DropdownField _resolutions;

        /// <summary>
        /// Переключатель размера текста
        /// </summary>
        readonly RadioGroup _textScale;

        /// <summary>
        /// Переключатели настроек вместе с чтением текущего значения из модели
        /// </summary>
        readonly List<(RadioGroup Group, Func<string> Read)> _choices = new List<(RadioGroup, Func<string>)>();

        /// <summary>
        /// Убывающая линия плашки подтверждения
        /// </summary>
        readonly VisualElement _confirmLine;

        /// <summary>
        /// Секундный отсчёт, пока открыт вопрос о режиме
        /// </summary>
        IVisualElementScheduledItem _countdown;

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Собирает лист настроек
        /// </summary>
        /// <param name="viewModel">Черновик и команды</param>
        /// <param name="ui">Разметка страниц</param>
        /// <param name="sound">Короткие звуки интерфейса</param>
        public SettingsPage(SettingsViewModel viewModel, UiTemplatesAsset ui, IUiSound sound)
            : base(ui.Settings, sound)
        {
            _viewModel = viewModel;
            ApplyViewModelLook();
            this.Q("MusicRow").EnableInClassList("is-hidden", !sound.HasMusic);
            this.Q("MusicTrackBlock").EnableInClassList("is-hidden", !sound.HasMusic);
            AddSection(SettingsViewModel.SCREEN_SECTION, "ScreenTab", "ScreenSection");
            AddSection(SettingsViewModel.SOUND_SECTION, "SoundTab", "SoundSection");
            AddSection(SettingsViewModel.TEXT_SECTION, "TextTab", "TextSection");

            _confirm = this.Q("Confirm");
            _confirmSeconds = this.Q<Label>("ConfirmSeconds");
            _confirmLine = this.Q("ConfirmLine");
            _apply = this.Q<Button>("ApplyButton");
            Bind("KeepButton", () => _viewModel.KeepCommand.Execute(null), UiSoundEnum.Confirm);
            Bind("RevertButton", () => _viewModel.RevertCommand.Execute(null), UiSoundEnum.Back);
            Bind("ResetButton", () => _viewModel.ResetCommand.Execute(null));
            Bind("ApplyButton", () => _viewModel.ApplyCommand.Execute(null), UiSoundEnum.Confirm);
            Bind("BackButton", GoBack, UiSoundEnum.Back);

            _modes = this.Q<RadioGroup>("Modes");
            _modes.SetValueWithoutNotify(viewModel.DisplayMode);
            _modes.RegisterCallback<ChangeEvent<string>>(evt =>
            {
                if (evt.target == _modes)
                    _viewModel.SetDisplayMode(evt.newValue);
            });

            _resolutions = this.Q<DropdownField>("Resolutions");
            _resolutions.choices = new List<string>(viewModel.ResolutionKeys);
            _resolutions.SetValueWithoutNotify(viewModel.Resolution);
            _resolutions.RegisterValueChangedCallback(evt => _viewModel.SetResolution(evt.newValue));

            BindVolume("MasterSlider", "MasterPercent", viewModel.Master, _viewModel.SetMaster);
            BindVolume("MusicSlider", "MusicPercent", viewModel.Music, _viewModel.SetMusic);
            BindVolume("EffectsSlider", "EffectsPercent", viewModel.Effects, _viewModel.SetEffects);

            _textScale = this.Q<RadioGroup>("TextScale");
            _textScale.SetValueWithoutNotify(viewModel.TextScale.ToString());
            _textScale.RegisterCallback<ChangeEvent<string>>(evt =>
            {
                if (evt.target == _textScale && int.TryParse(evt.newValue, out var scale))
                    _viewModel.SetTextScale(scale);
            });

            BindChoice("Brightness", () => _viewModel.Brightness.ToString(), key => _viewModel.SetBrightness(ToIndex(key)));
            BindChoice("ReduceMotion", () => Flag(_viewModel.ReduceMotion), key => _viewModel.SetReduceMotion(key == "1"));
            BindChoice("MusicTrack", () => _viewModel.MusicTrack.ToString(), key => _viewModel.SetMusicTrack(ToIndex(key)));
            BindChoice("UiSounds", () => Flag(_viewModel.UiSounds), key => _viewModel.SetUiSounds(key == "1"));
            BindChoice("VoiceSpeed", () => _viewModel.VoiceSpeed.ToString(), key => _viewModel.SetVoiceSpeed(ToIndex(key)));
            BindChoice("HighContrast", () => Flag(_viewModel.HighContrast), key => _viewModel.SetHighContrast(key == "1"));
            BindChoice("PlainFont", () => Flag(_viewModel.PlainFont), key => _viewModel.SetPlainFont(key == "1"));

            _viewModel.PropertyChanged += OnChanged;
            RegisterCallback<AttachToPanelEvent>(_ => ApplyScaleContext());
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                _viewModel.PropertyChanged -= OnChanged;
                _countdown?.Pause();
            });
            ShowSection(_viewModel.Section);
            RefreshChrome();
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
        /// Связывает кнопку раздела с его полями
        /// </summary>
        /// <param name="key">Ключ раздела</param>
        /// <param name="tabName">Имя кнопки в разметке</param>
        /// <param name="sectionName">Имя полей в разметке</param>
        void AddSection(string key, string tabName, string sectionName)
        {
            var tab = this.Q<Button>(tabName);
            _tabs.Add(key, tab);
            _sections.Add(key, this.Q(sectionName));
            Bind(tabName, () => _viewModel.SelectSection(key));
        }

        /// <summary>
        /// Связывает группу переключателей со значением модели
        /// </summary>
        /// <param name="name">Имя группы в разметке</param>
        /// <param name="read">Чтение текущего ключа из модели</param>
        /// <param name="set">Запись выбранного ключа в модель</param>
        void BindChoice(string name, Func<string> read, Action<string> set)
        {
            var group = this.Q<RadioGroup>(name);
            group.SetValueWithoutNotify(read());
            group.RegisterCallback<ChangeEvent<string>>(evt =>
            {
                if (evt.target == group)
                    set(evt.newValue);
            });
            _choices.Add((group, read));
        }

        /// <summary>
        /// Ключ переключателя «выключено» или «включено»
        /// </summary>
        /// <param name="value">Включено ли</param>
        /// <returns>«1» для включённого, «0» для выключенного</returns>
        static string Flag(bool value)
        {
            return value ? "1" : "0";
        }

        /// <summary>
        /// Читает номер варианта из ключа
        /// </summary>
        /// <param name="key">Ключ переключателя</param>
        /// <returns>Номер или 0, если ключ не число</returns>
        static int ToIndex(string key)
        {
            return int.TryParse(key, out var index) ? index : 0;
        }

        /// <summary>
        /// Ставит на лист размер текста, анимацию, яркость, контраст и шрифт из модели
        /// </summary>
        void ApplyViewModelLook()
        {
            ApplyLook(_viewModel.TextScale, _viewModel.ReduceMotion, _viewModel.Brightness, _viewModel.HighContrast, _viewModel.PlainFont);
        }

        /// <summary>
        /// Показывает в переключателях то, что сейчас в модели, например после сброса
        /// </summary>
        void SyncChoices()
        {
            foreach (var choice in _choices)
                choice.Group.SetValueWithoutNotify(choice.Read());
        }

        /// <summary>
        /// Плашка выезжает снизу, убывающая линия запускается заново
        /// </summary>
        void RestartConfirmLine()
        {
            _confirm.AddToClassList("is-entering");
            _confirm.schedule.Execute(() => _confirm.RemoveFromClassList("is-entering")).StartingIn(60);
            _confirmLine.AddToClassList("is-reset");
            _confirmLine.RemoveFromClassList("is-running");
            _confirmLine.schedule.Execute(() =>
            {
                _confirmLine.RemoveFromClassList("is-reset");
                _confirmLine.AddToClassList("is-running");
            }).StartingIn(60);
        }

        /// <summary>
        /// Связывает ползунок громкости с числом процентов
        /// </summary>
        /// <param name="sliderName">Имя ползунка в разметке</param>
        /// <param name="percentName">Имя числа в разметке</param>
        /// <param name="value">Текущее значение от 0 до 1</param>
        /// <param name="set">Запись значения</param>
        void BindVolume(string sliderName, string percentName, float value, Action<float> set)
        {
            var slider = this.Q<SliderFloat>(sliderName);
            var percent = this.Q<Label>(percentName);
            slider.SetValueWithoutNotify(value);
            percent.text = Percent(value);
            slider.RegisterCallback<ChangeEvent<float>>(evt =>
            {
                if (evt.target != slider)
                    return;

                percent.text = Percent(evt.newValue);
                set(evt.newValue);
            });
        }

        /// <summary>
        /// Показывает поля выбранного раздела
        /// </summary>
        /// <param name="section">Ключ раздела</param>
        void ShowSection(string section)
        {
            foreach (var pair in _tabs)
                pair.Value.EnableInClassList("is-current", pair.Key == section);

            foreach (var pair in _sections)
                pair.Value.EnableInClassList("is-current", pair.Key == section);
        }

        /// <summary>
        /// Проценты громкости
        /// </summary>
        /// <param name="value">Доля от 0 до 1</param>
        /// <returns>Текст процентов</returns>
        static string Percent(float value)
        {
            return Mathf.RoundToInt(value * 100f) + "%";
        }

        /// <summary>
        /// Обновляет «Применить» и вопрос о режиме
        /// </summary>
        void RefreshChrome()
        {
            _apply.SetEnabled(_viewModel.CanApply);
            _apply.EnableInClassList("is-ready", _viewModel.CanApply);
            _confirm.EnableInClassList("is-hidden", !_viewModel.ConfirmVisible);
            _confirmSeconds.text = _viewModel.ConfirmSeconds.ToString();
            var enabled = !_viewModel.ConfirmVisible;
            _modes.SetEnabled(enabled);
            _resolutions.SetEnabled(enabled);
        }

        /// <summary>
        /// Ставит масштаб для компонентов App UI
        /// </summary>
        void ApplyScaleContext()
        {
            Unity.AppUI.UI.VisualElementExtensions.ProvideContext(this, new ScaleContext(_viewModel.TextScaleName()));
        }

        /// <summary>
        /// Реакция на смену черновика
        /// </summary>
        /// <param name="sender">Модель</param>
        /// <param name="args">Имя свойства</param>
        void OnChanged(object sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName == nameof(SettingsViewModel.ConfirmVisible))
            {
                _countdown?.Pause();
                _countdown = _viewModel.ConfirmVisible ? schedule.Execute(_viewModel.TickConfirm).StartingIn(1000).Every(1000) : null;
                if (_viewModel.ConfirmVisible)
                    RestartConfirmLine();
                else
                    _confirmLine.RemoveFromClassList("is-running");
            }

            if (args.PropertyName == nameof(SettingsViewModel.Section))
            {
                ShowSection(_viewModel.Section);
                return;
            }

            if (args.PropertyName == nameof(SettingsViewModel.TextScale))
                ApplyScaleContext();

            if (args.PropertyName == nameof(SettingsViewModel.DisplayMode))
                _modes.SetValueWithoutNotify(_viewModel.DisplayMode);

            if (args.PropertyName == nameof(SettingsViewModel.Resolution))
                _resolutions.SetValueWithoutNotify(_viewModel.Resolution);

            ApplyViewModelLook();
            SyncChoices();
            RefreshChrome();
        }

        #endregion Private Methods
    }
}
