using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Ekpiroza
{
    /// <summary>
    /// Основа страницы: берёт разметку из UXML, а в коде оставляет только поведение.
    /// Вид задают стили, код лишь переключает классы состояния
    /// </summary>
    public abstract class PageBase : VisualElement
    {
        #region Fields

        /// <summary>
        /// Короткие звуки интерфейса
        /// </summary>
        readonly IUiSound _sound;

        /// <summary>
        /// Лист уже показан и фокус уже поставлен
        /// </summary>
        bool _shown;

        /// <summary>
        /// Кнопка под курсором, чтобы звук наведения играл один раз
        /// </summary>
        Button _hovered;

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Строит страницу из разметки
        /// </summary>
        /// <param name="tree">Разметка страницы</param>
        /// <param name="sound">Короткие звуки интерфейса</param>
        protected PageBase(VisualTreeAsset tree, IUiSound sound)
        {
            _sound = sound;
            AddToClassList("ekpiroza-page");
            tree.CloneTree(this);
            Root = this.Q("Root");
            RegisterCallback<PointerOverEvent>(OnPointerOver);
            RegisterCallback<AttachToPanelEvent>(OnAttach);
            RegisterCallback<DetachFromPanelEvent>(OnDetach);
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Корень листа: на нём лежат классы размера текста и состояния
        /// </summary>
        protected VisualElement Root { get; }

        #endregion Properties

        #region Protected Methods

        /// <summary>
        /// Возврат по Escape и по кнопке «Назад»
        /// </summary>
        protected abstract void GoBack();

        /// <summary>
        /// Ставит вид листа по сохранённым настройкам
        /// </summary>
        /// <param name="settings">Сохранённые настройки</param>
        protected void ApplyLook(GameSettings settings)
        {
            ApplyLook(settings.TextScale, settings.ReduceMotion, settings.Brightness, settings.HighContrast, settings.PlainFont);
        }

        /// <summary>
        /// Ставит классы вида на корень листа: размер текста, анимацию, яркость фона, контраст и шрифт
        /// </summary>
        /// <param name="textScale">0 мелкий, 1 обычный, 2 крупный</param>
        /// <param name="reduceMotion">Выключить переходы и угли</param>
        /// <param name="brightness">0 обычная, 1 темнее, 2 очень тёмная</param>
        /// <param name="highContrast">Повышенный контраст</param>
        /// <param name="plainFont">Простой шрифт в заголовках</param>
        protected void ApplyLook(int textScale, bool reduceMotion, int brightness, bool highContrast, bool plainFont)
        {
            SetTextScale(textScale);
            Root.EnableInClassList("ekpiroza-reduced-motion", reduceMotion);
            Root.EnableInClassList("ekpiroza-dim-1", brightness == 1);
            Root.EnableInClassList("ekpiroza-dim-2", brightness >= 2);
            Root.EnableInClassList("ekpiroza-contrast-high", highContrast);
            Root.EnableInClassList("ekpiroza-font-plain", plainFont);
        }

        /// <summary>
        /// Ставит размер текста: мелкий, обычный или крупный
        /// </summary>
        /// <param name="scale">0 мелкий, 1 обычный, 2 крупный</param>
        protected void SetTextScale(int scale)
        {
            Root.EnableInClassList("ekpiroza-scale-small", scale <= 0);
            Root.EnableInClassList("ekpiroza-scale-large", scale >= 2);
        }

        /// <summary>
        /// Привязывает действие к кнопке и добавляет щелчок
        /// </summary>
        /// <param name="name">Имя кнопки в разметке</param>
        /// <param name="action">Что сделать по нажатию</param>
        /// <param name="kind">Какой звук играть при нажатии</param>
        protected void Bind(string name, Action action, UiSoundEnum kind = UiSoundEnum.Click)
        {
            var button = this.Q<Button>(name);
            button.clicked += () =>
            {
                _sound.Play(kind);
                action();
            };
        }

        #endregion Protected Methods

        #region Private Methods

        /// <summary>
        /// Играет звук наведения, когда курсор впервые ложится на доступную кнопку
        /// </summary>
        /// <param name="evt">Курсор над элементом</param>
        void OnPointerOver(PointerOverEvent evt)
        {
            var target = evt.target as VisualElement;
            var button = target as Button ?? target?.GetFirstAncestorOfType<Button>();
            if (button == null || !button.enabledInHierarchy)
            {
                _hovered = null;
                return;
            }

            if (button == _hovered)
                return;

            _hovered = button;
            _sound.Play(UiSoundEnum.Hover);
        }

        /// <summary>
        /// Подписывается на переход и клавиши, потом показывает лист после первой раскладки: так переход стиля успевает начаться
        /// </summary>
        /// <param name="evt">Присоединение к панели</param>
        void OnAttach(AttachToPanelEvent evt)
        {
            SceneTransition.Leaving += OnLeaving;
            evt.destinationPanel.visualTree.RegisterCallback<KeyDownEvent>(OnKeyDown);
            RegisterCallbackOnce<GeometryChangedEvent>(_ => schedule.Execute(Show).StartingIn(32));
            schedule.Execute(Show).StartingIn(400);
        }

        /// <summary>
        /// Снимает подписки
        /// </summary>
        /// <param name="evt">Отсоединение от панели</param>
        void OnDetach(DetachFromPanelEvent evt)
        {
            SceneTransition.Leaving -= OnLeaving;
            evt.originPanel.visualTree.UnregisterCallback<KeyDownEvent>(OnKeyDown);
        }

        /// <summary>
        /// Проявляет лист. Фокус не ставим: кнопка выделяется при наведении или по Tab
        /// </summary>
        void Show()
        {
            if (_shown)
                return;

            _shown = true;
            Root.RemoveFromClassList("is-hidden");
        }

        /// <summary>
        /// Гасит лист, пока грузится следующая сцена
        /// </summary>
        void OnLeaving()
        {
            Root.AddToClassList("is-leaving");
        }

        /// <summary>
        /// Escape возвращает назад
        /// </summary>
        /// <param name="evt">Нажатая клавиша</param>
        void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode != KeyCode.Escape)
                return;

            _sound.Play(UiSoundEnum.Back);
            GoBack();
            evt.StopPropagation();
        }

        #endregion Private Methods
    }
}
