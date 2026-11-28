using NUnit.Framework;

namespace Ekpiroza
{
    /// <summary>
    /// Проверяет круг голосов главного меню
    /// </summary>
    public sealed class MainMenuViewModelTests
    {
        #region Public Methods

        /// <summary>
        /// На листе по одной реплике у каждого говорящего, в порядке первого появления
        /// </summary>
        [Test]
        public void FirstRoundHasOneLinePerSpeaker()
        {
            var viewModel = Create();

            Assert.AreEqual(2, viewModel.Voices.Count);
            Assert.AreEqual("а1", viewModel.Voices[0].Text);
            Assert.AreEqual("б1", viewModel.Voices[1].Text);
        }

        /// <summary>
        /// Следующий круг берёт вторые реплики, а когда у голоса реплики кончились, он начинает сначала
        /// </summary>
        [Test]
        public void RoundsWalkEachSpeakerListAndWrapAround()
        {
            var viewModel = Create();

            viewModel.NextRound();
            Assert.AreEqual("а2", viewModel.Voices[0].Text);
            Assert.AreEqual("б2", viewModel.Voices[1].Text);

            viewModel.NextRound();
            Assert.AreEqual("а3", viewModel.Voices[0].Text);
            Assert.AreEqual("б1", viewModel.Voices[1].Text);
        }

        /// <summary>
        /// Смена круга сообщает листу, что реплики изменились
        /// </summary>
        [Test]
        public void NextRoundRaisesVoicesChanged()
        {
            var viewModel = Create();
            var raised = false;
            viewModel.PropertyChanged += (sender, args) => raised |= args.PropertyName == nameof(MainMenuViewModel.Voices);

            viewModel.NextRound();

            Assert.IsTrue(raised);
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Собирает модель с тестовыми репликами
        /// </summary>
        /// <returns>Модель главного меню</returns>
        static MainMenuViewModel Create()
        {
            var content = new FakeContent(
                new VoiceLine("Слух", "а1"),
                new VoiceLine("Тишина", "б1"),
                new VoiceLine("Слух", "а2"),
                new VoiceLine("Тишина", "б2"),
                new VoiceLine("Слух", "а3"));
            return new MainMenuViewModel(new FakeRouter(), content, new FakeQuit());
        }

        #endregion Private Methods
    }
}
