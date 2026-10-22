using System;
using System.Collections.Generic;
using Unity.AppUI.Core;
using Unity.AppUI.MVVM;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace Ekpiroza
{

/// <summary>
/// Лист настроек: разделы слева, значения справа
/// </summary>
public sealed class SettingsPage : VisualElement
{
    #region Fields

    /// <summary>
    /// Модель экрана
    /// </summary>
    readonly SettingsViewModel _viewModel;

    /// <summary>
    /// Кнопки разделов
    /// </summary>
    readonly Dictionary<string, Unity.AppUI.UI.Button> _sections = new Dictionary<string, Unity.AppUI.UI.Button>();

    /// <summary>
    /// Кнопка «Применить»
    /// </summary>
    Unity.AppUI.UI.Button _apply;

    /// <summary>
    /// Лист настроек
    /// </summary>
    SheetView _sheet;

    /// <summary>
    /// Полоса подтверждения режима
    /// </summary>
    VisualElement _confirm;

    /// <summary>
    /// Текст таймера
    /// </summary>
    Label _confirmLabel;

    /// <summary>
    /// Переключатель режима окна
    /// </summary>
    RadioGroup _modes;

    /// <summary>
    /// Список разрешений
    /// </summary>
    DropdownField _resolutions;

    /// <summary>
    /// Переключатель синхронизации
    /// </summary>
    UnityEngine.UIElements.Toggle _vSync;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Собирает лист настроек
    /// </summary>
    /// <param name="viewModel">Черновик и команды</param>
    public SettingsPage(SettingsViewModel viewModel)
    {
        _viewModel = viewModel;
        _sheet = new SheetView("Настройки", "Экран, звук и текст");
        _sheet.UseTextScale(viewModel.TextScale);
        var sheet = _sheet;
        AddSection(sheet, SettingsViewModel.ScreenSection, "Экран");
        AddSection(sheet, SettingsViewModel.SoundSection, "Звук");
        AddSection(sheet, SettingsViewModel.TextSection, "Текст");

        _confirm = new VisualElement();
        _confirm.AddToClassList("ekpiroza-confirm");
        _confirmLabel = new Label();
        _confirmLabel.AddToClassList("ekpiroza-copy");
        _confirm.Add(_confirmLabel);
        _confirm.Add(SheetView.FlatButton("Оставить", () => _viewModel.KeepCommand.Execute(null)));
        sheet.Actions.Add(_confirm);

        sheet.Actions.Add(SheetView.FlatButton("По умолчанию", () => _viewModel.ResetCommand.Execute(null)));
        _apply = SheetView.FlatButton("Применить", () => _viewModel.ApplyCommand.Execute(null));
        _apply.AddToClassList("ekpiroza-apply");
        sheet.Actions.Add(_apply);
        sheet.Actions.Add(SheetView.FlatButton("Назад", () => _viewModel.GoBackCommand.Execute(null)));

        Add(sheet);
        _viewModel.PropertyChanged += OnChanged;
        RegisterCallback<AttachToPanelEvent>(_ =>
        {
            ApplyScale();
            panel.visualTree.RegisterCallback<KeyDownEvent>(OnEscape, TrickleDown.TrickleDown);
        });
        RegisterCallback<DetachFromPanelEvent>(_ => _viewModel.PropertyChanged -= OnChanged);
        ShowSection(_viewModel.Section);
        RefreshChrome();
        schedule.Execute(_viewModel.TickConfirm).Every(1000);
    }

    #endregion Constructors

    #region Private Methods

    /// <summary>
    /// Добавляет кнопку раздела
    /// </summary>
    /// <param name="sheet">Лист</param>
    /// <param name="key">Ключ раздела</param>
    /// <param name="title">Надпись</param>
    void AddSection(SheetView sheet, string key, string title)
    {
        Unity.AppUI.UI.Button button = SheetView.FlatButton(title, () => _viewModel.SelectSection(key));
        _sections.Add(key, button);
        sheet.Index.Add(button);
    }

    /// <summary>
    /// Показывает поля выбранного раздела
    /// </summary>
    /// <param name="section">Ключ раздела</param>
    void ShowSection(string section)
    {
        var sheet = this.Q<SheetView>();
        if (sheet == null)
            return;

        sheet.Content.Clear();
        foreach (var pair in _sections)
            pair.Value.EnableInClassList("is-current", pair.Key == section);

        if (section == SettingsViewModel.SoundSection)
            BuildSound(sheet.Content);
        else if (section == SettingsViewModel.TextSection)
            BuildText(sheet.Content);
        else
            BuildScreen(sheet.Content);
    }

    /// <summary>
    /// Поля режима окна
    /// </summary>
    /// <param name="content">Правая колонка</param>
    void BuildScreen(VisualElement content)
    {
        content.Add(Heading("Режим"));
        _modes = new RadioGroup();
        _modes.style.flexDirection = FlexDirection.Column;
        _modes.Add(Mode(SettingsViewModel.Windowed, "В окне"));
        _modes.Add(Mode(SettingsViewModel.Borderless, "Без рамки"));
        _modes.Add(Mode(SettingsViewModel.Exclusive, "Полный экран"));
        _modes.SetValueWithoutNotify(_viewModel.DisplayMode);
        _modes.RegisterCallback<ChangeEvent<string>>(evt =>
        {
            if (evt.target != _modes)
                return;

            _viewModel.SetDisplayMode(evt.newValue);
        });
        content.Add(_modes);

        content.Add(Heading("Разрешение"));
        var choices = new List<string>(_viewModel.ResolutionKeys);
        var index = choices.IndexOf(_viewModel.Resolution);
        if (index < 0)
            index = 0;
        _resolutions = new DropdownField(choices, index);
        _resolutions.AddToClassList("ekpiroza-dropdown");
        _resolutions.RegisterValueChangedCallback(evt => _viewModel.SetResolution(evt.newValue));
        content.Add(_resolutions);

        _vSync = new UnityEngine.UIElements.Toggle("Вертикальная синхронизация");
        _vSync.AddToClassList("ekpiroza-toggle");
        _vSync.SetValueWithoutNotify(_viewModel.VSync);
        _vSync.RegisterValueChangedCallback(evt => _viewModel.SetVSync(evt.newValue));
        content.Add(_vSync);
        SetDisplayEnabled(!_viewModel.ConfirmVisible);
    }

    /// <summary>
    /// Поля громкости
    /// </summary>
    /// <param name="content">Правая колонка</param>
    void BuildSound(VisualElement content)
    {
        content.Add(Heading("Громкость"));
        content.Add(Volume("Общая", _viewModel.Master, _viewModel.SetMaster));
        content.Add(Volume("Музыка", _viewModel.Music, _viewModel.SetMusic));
        content.Add(Volume("Эффекты", _viewModel.Effects, _viewModel.SetEffects));
        var note = new Label("Общая громкость действует сразу. Музыка и эффекты запоминаются и включатся, когда в игре появится звук.");
        note.AddToClassList("ekpiroza-note");
        content.Add(note);
    }

    /// <summary>
    /// Поля размера текста
    /// </summary>
    /// <param name="content">Правая колонка</param>
    void BuildText(VisualElement content)
    {
        content.Add(Heading("Размер"));
        var group = new RadioGroup();
        group.Add(Mode("0", "Мелкий"));
        group.Add(Mode("1", "Обычный"));
        group.Add(Mode("2", "Крупный"));
        group.SetValueWithoutNotify(_viewModel.TextScale.ToString());
        group.RegisterCallback<ChangeEvent<string>>(evt =>
        {
            if (evt.target != group)
                return;

            if (int.TryParse(evt.newValue, out var scale))
                _viewModel.SetTextScale(scale);
        });
        content.Add(group);
        var note = new Label("Размер виден сразу и запоминается.");
        note.AddToClassList("ekpiroza-note");
        content.Add(note);
    }

    /// <summary>
    /// Строка громкости с числом процентов
    /// </summary>
    /// <param name="title">Подпись</param>
    /// <param name="value">Значение от 0 до 1</param>
    /// <param name="set">Запись значения</param>
    /// <returns>Строка</returns>
    VisualElement Volume(string title, float value, Action<float> set)
    {
        var row = new VisualElement();
        row.AddToClassList("ekpiroza-row");
        var name = new Label(title);
        name.AddToClassList("ekpiroza-row-label");
        var percent = new Label(Percent(value));
        percent.AddToClassList("ekpiroza-percent");
        var slider = new SliderFloat();
        slider.lowValue = 0f;
        slider.highValue = 1f;
        slider.value = value;
        slider.AddToClassList("ekpiroza-slider");
        slider.RegisterCallback<ChangeEvent<float>>(evt =>
        {
            if (evt.target != slider)
                return;

            percent.text = Percent(evt.newValue);
            set(evt.newValue);
        });
        row.Add(name);
        row.Add(slider);
        row.Add(percent);
        return row;
    }

    /// <summary>
    /// Пункт режима
    /// </summary>
    /// <param name="key">Ключ</param>
    /// <param name="label">Надпись</param>
    /// <returns>Пункт</returns>
    static Radio Mode(string key, string label)
    {
        var radio = new Radio();
        radio.key = key;
        radio.label = label;
        return radio;
    }

    /// <summary>
    /// Заголовок блока
    /// </summary>
    /// <param name="text">Текст</param>
    /// <returns>Надпись</returns>
    static Label Heading(string text)
    {
        var label = new Label(text);
        label.AddToClassList("ekpiroza-heading");
        return label;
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
        _confirm.style.display = _viewModel.ConfirmVisible ? DisplayStyle.Flex : DisplayStyle.None;
        _confirmLabel.text = "Оставить этот режим? " + _viewModel.ConfirmSeconds;
        SetDisplayEnabled(!_viewModel.ConfirmVisible);
    }

    /// <summary>
    /// Включает или прячет правку экрана, пока ждётся ответ
    /// </summary>
    /// <param name="enabled">Можно ли менять режим</param>
    void SetDisplayEnabled(bool enabled)
    {
        if (_modes != null)
            _modes.SetEnabled(enabled);
        if (_resolutions != null)
            _resolutions.SetEnabled(enabled);
        if (_vSync != null)
            _vSync.SetEnabled(enabled);
    }

    /// <summary>
    /// Ставит масштаб листа
    /// </summary>
    void ApplyScale()
    {
        Unity.AppUI.UI.VisualElementExtensions.ProvideContext(this, new ScaleContext(_viewModel.TextScaleName()));
    }

    /// <summary>
    /// Реакция на смену черновика
    /// </summary>
    /// <param name="sender">Модель</param>
    /// <param name="args">Имя свойства</param>
    void OnChanged(object sender, System.ComponentModel.PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(SettingsViewModel.Section))
        {
            ShowSection(_viewModel.Section);
            return;
        }

        if (args.PropertyName == nameof(SettingsViewModel.TextScale))
        {
            _sheet.UseTextScale(_viewModel.TextScale);
            ApplyScale();
        }

        if (args.PropertyName == nameof(SettingsViewModel.DisplayMode) && _modes != null)
            _modes.SetValueWithoutNotify(_viewModel.DisplayMode);

        if (args.PropertyName == nameof(SettingsViewModel.Resolution) && _resolutions != null)
            _resolutions.SetValueWithoutNotify(_viewModel.Resolution);

        if (args.PropertyName == nameof(SettingsViewModel.VSync) && _vSync != null)
            _vSync.SetValueWithoutNotify(_viewModel.VSync);

        RefreshChrome();
    }

    /// <summary>
    /// Возврат по Escape
    /// </summary>
    /// <param name="evt">Клавиша</param>
    void OnEscape(KeyDownEvent evt)
    {
        if (evt.keyCode != KeyCode.Escape)
            return;

        _viewModel.GoBackCommand.Execute(null);
        evt.StopPropagation();
    }

    #endregion Private Methods
}
}
