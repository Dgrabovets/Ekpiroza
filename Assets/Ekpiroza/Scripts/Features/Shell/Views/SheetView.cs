using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Ekpiroza
{

/// <summary>
/// Лист: заголовок, указатель слева, текст справа, действия внизу
/// </summary>
public sealed class SheetView : VisualElement
{
    #region Fields

    /// <summary>
    /// Кадр ролика за листом
    /// </summary>
    VisualElement _backdrop;

    /// <summary>
    /// Заголовок
    /// </summary>
    Label _title;

    /// <summary>
    /// Строка под заголовком
    /// </summary>
    Label _lead;

    /// <summary>
    /// Сноска внизу текста
    /// </summary>
    Label _note;

    /// <summary>
    /// Короткие сноски по кругу
    /// </summary>
    string[] _notes = Array.Empty<string>();

    /// <summary>
    /// Какая сноска видна
    /// </summary>
    int _noteIndex;

    /// <summary>
    /// Непрозрачность сноски, которую ведут тики
    /// </summary>
    float _noteOpacity = 1f;

    /// <summary>
    /// Множитель букв: мелкий, обычный, крупный
    /// </summary>
    float _textScale = 1f;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Собирает раму листа
    /// </summary>
    /// <param name="title">Заголовок</param>
    /// <param name="lead">Строка под заголовком</param>
    public SheetView(string title, string lead)
    {
        AddToClassList("ekpiroza-root");
        style.flexGrow = 1;
        style.width = Length.Percent(100);
        style.height = Length.Percent(100);
        style.opacity = 0f;

        _backdrop = new VisualElement();
        _backdrop.AddToClassList("ekpiroza-backdrop");
        _backdrop.pickingMode = PickingMode.Ignore;
        Add(_backdrop);

        var frame = new VisualElement();
        frame.AddToClassList("ekpiroza-frame");
        Add(frame);

        _title = new Label(title);
        _title.AddToClassList("ekpiroza-title");
        frame.Add(_title);

        if (!string.IsNullOrEmpty(lead))
        {
            _lead = new Label(lead);
            _lead.AddToClassList("ekpiroza-lead");
            frame.Add(_lead);
        }

        var body = new VisualElement();
        body.AddToClassList("ekpiroza-body");
        frame.Add(body);

        Index = new VisualElement();
        Index.AddToClassList("ekpiroza-index");
        body.Add(Index);

        Content = new ScrollView(ScrollViewMode.Vertical);
        Content.AddToClassList("ekpiroza-content");
        Content.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
        Content.verticalScrollerVisibility = ScrollerVisibility.Auto;
        Content.contentContainer.style.alignItems = Align.FlexStart;
        Content.contentContainer.style.flexGrow = 0;
        body.Add(Content);

        _note = new Label();
        _note.AddToClassList("ekpiroza-note");
        _note.style.display = DisplayStyle.None;
        Content.Add(_note);

        Actions = new VisualElement();
        Actions.AddToClassList("ekpiroza-actions");
        frame.Add(Actions);
        UseTextScale(1);
        Content.contentContainer.RegisterCallback<AttachToPanelEvent>(OnContentChild);
        RegisterCallback<GeometryChangedEvent>(OnGeometry);
        schedule.Execute(PullBackdrop).Every(200);
        schedule.Execute(DriftBackdrop).Every(16);
        schedule.Execute(FadeIn).Every(16).Until(FadedIn);
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Колонка слева
    /// </summary>
    public VisualElement Index { get; }

    /// <summary>
    /// Текст справа
    /// </summary>
    public ScrollView Content { get; }

    /// <summary>
    /// Кнопки внизу
    /// </summary>
    public VisualElement Actions { get; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Ставит размер текста листа: 0 мелкий, 1 обычный, 2 крупный
    /// </summary>
    /// <param name="scale">Индекс размера</param>
    public void UseTextScale(int scale)
    {
        EnableInClassList("ekpiroza-scale-small", scale <= 0);
        EnableInClassList("ekpiroza-scale-medium", scale == 1);
        EnableInClassList("ekpiroza-scale-large", scale >= 2);
        _textScale = scale <= 0 ? 0.86f : scale >= 2 ? 1.18f : 1f;
        Fit(layout.width, layout.height);
    }

    /// <summary>
    /// Показывает короткие сноски по кругу
    /// </summary>
    /// <param name="notes">Фразы</param>
    public void PlayNotes(string[] notes)
    {
        _notes = notes ?? Array.Empty<string>();
        _noteIndex = 0;
        if (_notes.Length == 0)
        {
            _note.style.display = DisplayStyle.None;
            return;
        }

        _note.text = _notes[0];
        _note.style.display = DisplayStyle.Flex;
        _note.RemoveFromHierarchy();
        Content.Add(_note);
        if (_notes.Length < 2)
            return;

        schedule.Execute(NextNote).Every(4200);
    }

    /// <summary>
    /// Кнопка без плашки, в цвете листа
    /// </summary>
    /// <param name="title">Надпись</param>
    /// <param name="click">Действие</param>
    /// <returns>Кнопка</returns>
    public static Unity.AppUI.UI.Button FlatButton(string title, Action click)
    {
        var button = new Unity.AppUI.UI.Button(click);
        button.quiet = true;
        button.title = title;
        button.size = Unity.AppUI.UI.Size.L;
        button.AddToClassList("ekpiroza-nav-button");
        return button;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Подгоняет поля и буквы под размер окна
    /// </summary>
    /// <param name="evt">Новый размер листа</param>
    void OnGeometry(GeometryChangedEvent evt)
    {
        Fit(evt.newRect.width, evt.newRect.height);
    }

    /// <summary>
    /// Подгоняет буквы, когда в текст листа добавили элемент
    /// </summary>
    /// <param name="evt">Присоединение к панели</param>
    void OnContentChild(AttachToPanelEvent evt)
    {
        if (evt.target == Content.contentContainer)
            return;

        Fit(layout.width, layout.height);
    }

    /// <summary>
    /// Ставит поля, размер букв и класс узкой рамы
    /// </summary>
    /// <param name="width">Ширина листа</param>
    /// <param name="height">Высота листа</param>
    void Fit(float width, float height)
    {
        if (float.IsNaN(width) || float.IsNaN(height) || height < 64f)
            return;

        var metrics = MenuLayout.Measure(width, height, _textScale);
        style.paddingTop = metrics.Pad;
        style.paddingBottom = metrics.Pad;
        style.paddingLeft = metrics.Pad * 1.4f;
        style.paddingRight = metrics.Pad * 1.4f;
        _title.style.fontSize = metrics.TitleSize;
        _title.style.height = metrics.TitleSize * 1.15f;
        if (_lead != null)
            _lead.style.fontSize = metrics.BodySize;

        UQueryExtensions.Query<Label>(this, null, "ekpiroza-copy").ForEach(copy => copy.style.fontSize = metrics.BodySize);
        EnableInClassList("ekpiroza-stack", metrics.StackColumns);
    }

    /// <summary>
    /// Кладёт кадр ролика на задний элемент, когда он готов
    /// </summary>
    void PullBackdrop()
    {
        if (MenuBackdrop.Instance != null && MenuBackdrop.Texture != null && BackdropFrames.ShowVideo(MenuBackdrop.Instance.IsPlaying, MenuBackdrop.Instance.Frame))
        {
            _backdrop.style.backgroundImage = Background.FromRenderTexture(MenuBackdrop.Texture);
            _backdrop.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop;
            return;
        }

        if (MenuBackdrop.Still != null)
        {
            _backdrop.style.backgroundImage = Background.FromTexture2D(MenuBackdrop.Still);
            _backdrop.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop;
        }
    }

    /// <summary>
    /// Медленно дышит кадром, чтобы даже пауза в ролике не замирала
    /// </summary>
    void DriftBackdrop()
    {
        var wave = Mathf.PingPong(Time.unscaledTime * 0.04f, 1f);
        var scale = Mathf.Lerp(1.04f, 1.1f, wave);
        _backdrop.style.scale = new Scale(Vector2.one * scale);
    }

    /// <summary>
    /// Проявляет лист
    /// </summary>
    void FadeIn()
    {
        var next = Mathf.MoveTowards(resolvedStyle.opacity, 1f, Time.unscaledDeltaTime * 2.4f);
        style.opacity = next;
        style.translate = new Translate(0f, Mathf.Lerp(18f, 0f, next));
    }

    /// <summary>
    /// Лист уже виден
    /// </summary>
    /// <returns>Истина, когда непрозрачность дошла до единицы</returns>
    bool FadedIn()
    {
        return resolvedStyle.opacity >= 0.99f;
    }

    /// <summary>
    /// Следующая сноска
    /// </summary>
    void NextNote()
    {
        if (_notes.Length < 2)
            return;

        _noteIndex = NoteReel.Next(_noteIndex, _notes.Length);
        _note.text = _notes[_noteIndex];
        _noteOpacity = 0f;
        _note.style.opacity = 0f;
        schedule.Execute(FadeNote).Every(16).Until(NoteFadedIn);
    }

    /// <summary>
    /// Проявляет сноску
    /// </summary>
    void FadeNote()
    {
        _noteOpacity = Mathf.MoveTowards(_noteOpacity, 1f, Time.unscaledDeltaTime * 2.4f);
        _note.style.opacity = _noteOpacity;
    }

    /// <summary>
    /// Сноска уже видна
    /// </summary>
    /// <returns>Истина, когда непрозрачность дошла до единицы</returns>
    bool NoteFadedIn()
    {
        return _noteOpacity >= 0.99f;
    }

    #endregion Private Methods
}
}
