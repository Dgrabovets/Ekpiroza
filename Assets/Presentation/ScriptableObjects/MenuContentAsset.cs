using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ekpiroza
{
    /// <summary>
    /// Тексты главного меню и листов «Об игре» и «Об авторе». Правятся в инспекторе
    /// </summary>
    [CreateAssetMenu(menuName = "Ekpiroza/Menu Content", fileName = "MenuContent")]
    public sealed class MenuContentAsset : ScriptableObject, IMenuContent
    {
        #region Fields

        /// <summary>
        /// Абзац справа в главном меню
        /// </summary>
        [SerializeField] List<VoiceData> _voices = new List<VoiceData>();

        /// <summary>
        /// Листы по экранам
        /// </summary>
        [SerializeField] List<StoryPageData> _pages = new List<StoryPageData>();

        #endregion Fields

        #region Properties

        /// <inheritdoc cref="IMenuContent.Voices"/>
        public IReadOnlyList<VoiceLine> Voices => _voices.Select(voice => voice.ToDomain()).ToList();

        #endregion Properties

        #region Public Methods

        /// <inheritdoc cref="IMenuContent.For"/>
        public StoryCopy For(MenuScreenEnum screen)
        {
            foreach (var page in _pages)
            {
                if (page.Screen == screen)
                    return page.ToDomain();
            }

            throw new ArgumentOutOfRangeException(nameof(screen));
        }

        #endregion Public Methods
    }
}
