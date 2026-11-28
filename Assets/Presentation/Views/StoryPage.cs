using UnityEngine.UIElements;

namespace Ekpiroza
{
    /// <summary>
    /// Лист с текстом об игре или об авторе
    /// </summary>
    public sealed class StoryPage : PageBase
    {
        #region Fields

        /// <summary>
        /// Команда возврата
        /// </summary>
        readonly StoryViewModel _viewModel;

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Собирает лист и кнопку «Назад»
        /// </summary>
        /// <param name="viewModel">Текст и возврат</param>
        /// <param name="settings">Сохранённый размер текста</param>
        /// <param name="ui">Разметка страниц</param>
        /// <param name="sound">Короткие звуки интерфейса</param>
        public StoryPage(StoryViewModel viewModel, IGameSettingsService settings, UiTemplatesAsset ui, IUiSound sound)
            : base(ui.Story, sound)
        {
            _viewModel = viewModel;
            ApplyLook(settings.Current);
            this.Q<Label>("Title").text = viewModel.Title;
            this.Q<Label>("Lead").text = viewModel.Lead;
            var content = this.Q<ScrollView>("Content");
            foreach (var section in viewModel.Sections)
            {
                var block = ui.StoryBlock.Instantiate();
                block.Q<Label>("Heading").text = section.Heading;
                block.Q<Label>("Body").text = section.Body;
                content.Add(block);
            }

            Bind("BackButton", GoBack, UiSoundEnum.Back);
        }

        #endregion Constructors

        #region Protected Methods

        /// <inheritdoc cref="PageBase.GoBack"/>
        protected override void GoBack()
        {
            _viewModel.GoBackCommand.Execute(null);
        }

        #endregion Protected Methods
    }
}
