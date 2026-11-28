using NUnit.Framework;

namespace Ekpiroza
{
    /// <summary>
    /// Проверяет черновик настроек: применить, оставить, откат по таймеру и сброс
    /// </summary>
    public sealed class SettingsViewModelTests
    {
        #region Public Methods

        /// <summary>
        /// «Применить» включается только после изменения и открывает вопрос с отсчётом
        /// </summary>
        [Test]
        public void ApplyStartsConfirmOnlyAfterTheDraftChanges()
        {
            var settings = new FakeSettings();
            var viewModel = Create(settings);
            Assert.IsFalse(viewModel.CanApply);

            viewModel.SetDisplayMode(SettingsViewModel.WINDOWED);
            Assert.IsTrue(viewModel.CanApply);

            viewModel.ApplyCommand.Execute(null);
            Assert.IsTrue(viewModel.ConfirmVisible);
            Assert.AreEqual(SettingsViewModel.CONFIRM_DURATION, viewModel.ConfirmSeconds);
            Assert.AreEqual(DisplayModeEnum.Windowed, settings.Applied.DisplayMode);
            Assert.IsFalse(viewModel.CanApply);
        }

        /// <summary>
        /// Если ответа нет, через отсчёт возвращается прежний режим
        /// </summary>
        [Test]
        public void ConfirmTimeoutRestoresThePreviousDisplay()
        {
            var settings = new FakeSettings();
            var viewModel = Create(settings);
            viewModel.SetDisplayMode(SettingsViewModel.WINDOWED);
            viewModel.ApplyCommand.Execute(null);

            for (var i = 0; i < SettingsViewModel.CONFIRM_DURATION; i++)
                viewModel.TickConfirm();

            Assert.IsFalse(viewModel.ConfirmVisible);
            Assert.AreEqual(DisplayModeEnum.Exclusive, settings.Applied.DisplayMode);
            Assert.AreEqual(SettingsViewModel.EXCLUSIVE, viewModel.DisplayMode);
        }

        /// <summary>
        /// «Оставить» сохраняет режим и закрывает вопрос
        /// </summary>
        [Test]
        public void KeepSavesTheDraft()
        {
            var settings = new FakeSettings();
            var viewModel = Create(settings);
            viewModel.SetDisplayMode(SettingsViewModel.WINDOWED);
            viewModel.ApplyCommand.Execute(null);

            viewModel.KeepCommand.Execute(null);

            Assert.IsFalse(viewModel.ConfirmVisible);
            Assert.AreEqual(DisplayModeEnum.Windowed, settings.Current.DisplayMode);
        }

        /// <summary>
        /// «По умолчанию» возвращает значения в черновик и не открывает вопрос сам
        /// </summary>
        [Test]
        public void ResetFillsTheDraftWithoutAskingTheQuestion()
        {
            var viewModel = Create(new FakeSettings());

            viewModel.ResetCommand.Execute(null);

            Assert.IsFalse(viewModel.ConfirmVisible);
            Assert.AreEqual(GameSettings.CreateDefault().Music, viewModel.Music);
            Assert.AreEqual(SettingsViewModel.BORDERLESS, viewModel.DisplayMode);
            Assert.IsTrue(viewModel.CanApply);
        }

        /// <summary>
        /// «Вернуть» сразу возвращает прежний режим и закрывает вопрос
        /// </summary>
        [Test]
        public void RevertCommandRestoresThePreviousDisplay()
        {
            var settings = new FakeSettings();
            var viewModel = Create(settings);
            viewModel.SetDisplayMode(SettingsViewModel.WINDOWED);
            viewModel.ApplyCommand.Execute(null);

            viewModel.RevertCommand.Execute(null);

            Assert.IsFalse(viewModel.ConfirmVisible);
            Assert.AreEqual(DisplayModeEnum.Exclusive, settings.Applied.DisplayMode);
        }

        /// <summary>
        /// Остальные настройки запоминаются сразу, как только их меняют
        /// </summary>
        [Test]
        public void PreferencesAreStoredImmediately()
        {
            var settings = new FakeSettings();
            var viewModel = Create(settings);

            viewModel.SetMusicTrack(2);
            viewModel.SetVoiceSpeed(3);
            viewModel.SetReduceMotion(true);

            Assert.AreEqual(2, settings.Current.MusicTrack);
            Assert.AreEqual(3, settings.Current.VoiceSpeed);
            Assert.IsTrue(settings.Current.ReduceMotion);
        }

        /// <summary>
        /// Значения вне допустимого ряда прижимаются к границам
        /// </summary>
        [Test]
        public void PreferenceIndexesStayInsideTheirRange()
        {
            var viewModel = Create(new FakeSettings());

            viewModel.SetBrightness(9);
            viewModel.SetVoiceSpeed(-4);

            Assert.AreEqual(2, viewModel.Brightness);
            Assert.AreEqual(0, viewModel.VoiceSpeed);
        }

        /// <summary>
        /// «По умолчанию» возвращает и остальные настройки
        /// </summary>
        [Test]
        public void ResetRestoresPreferences()
        {
            var settings = new FakeSettings();
            var viewModel = Create(settings);
            viewModel.SetPlainFont(true);

            viewModel.ResetCommand.Execute(null);

            Assert.IsFalse(settings.Current.PlainFont);
            Assert.IsFalse(viewModel.PlainFont);
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Собирает модель с настройками в памяти
        /// </summary>
        /// <param name="settings">Настройки в памяти</param>
        /// <returns>Модель настроек</returns>
        static SettingsViewModel Create(FakeSettings settings)
        {
            return new SettingsViewModel(settings, new FakeRouter(), new FakeSound());
        }

        #endregion Private Methods
    }
}
