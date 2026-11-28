using System.Collections.Generic;

namespace Ekpiroza
{
    /// <summary>
    /// Тексты меню в памяти
    /// </summary>
    internal sealed class FakeContent : IMenuContent
    {
        #region Constructors

        /// <summary>
        /// Берёт голоса из списка, а без списка два голоса по одной реплике
        /// </summary>
        /// <param name="voices">Реплики голосов</param>
        public FakeContent(params VoiceLine[] voices)
        {
            Voices = voices.Length > 0 ? voices : new[] { new VoiceLine("Слух", "Раз"), new VoiceLine("Тишина", "Два") };
        }

        #endregion Constructors

        #region Properties

        /// <inheritdoc cref="IMenuContent.Voices"/>
        public IReadOnlyList<VoiceLine> Voices { get; }

        #endregion Properties

        #region Public Methods

        /// <inheritdoc cref="IMenuContent.For"/>
        public StoryCopy For(MenuScreenEnum screen)
        {
            return new StoryCopy("Заголовок", "Подзаголовок", new[] { new StorySection("Раздел", "Текст") });
        }

        #endregion Public Methods
    }
}
