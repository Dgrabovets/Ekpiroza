using System.Collections.Generic;
using UnityEngine;

namespace Ekpiroza
{
    /// <summary>
    /// Короткие звуки интерфейса и треки музыки, назначаются в инспекторе
    /// </summary>
    [CreateAssetMenu(menuName = "Ekpiroza/UI Sounds", fileName = "UiSounds")]
    public sealed class UiSoundsAsset : ScriptableObject
    {
        #region Fields

        /// <summary>
        /// Курсор лёг на кнопку или карточку
        /// </summary>
        [SerializeField] AudioClip _hover;

        /// <summary>
        /// Обычное нажатие
        /// </summary>
        [SerializeField] AudioClip _click;

        /// <summary>
        /// Возврат назад
        /// </summary>
        [SerializeField] AudioClip _back;

        /// <summary>
        /// Выбор карточки
        /// </summary>
        [SerializeField] AudioClip _select;

        /// <summary>
        /// Подтверждение настройки
        /// </summary>
        [SerializeField] AudioClip _confirm;

        /// <summary>
        /// Треки музыки меню в порядке выбора в настройках
        /// </summary>
        [SerializeField] List<AudioClip> _tracks = new List<AudioClip>();

        #endregion Fields

        #region Public Methods

        /// <summary>
        /// Отдаёт звук нужного вида
        /// </summary>
        /// <param name="kind">Какой звук</param>
        /// <returns>Звук или пусто, если он не назначен</returns>
        public AudioClip Clip(UiSoundEnum kind)
        {
            switch (kind)
            {
                case UiSoundEnum.Hover:
                    return _hover;
                case UiSoundEnum.Back:
                    return _back;
                case UiSoundEnum.Select:
                    return _select;
                case UiSoundEnum.Confirm:
                    return _confirm;
                default:
                    return _click;
            }
        }

        /// <summary>
        /// Отдаёт трек музыки по номеру
        /// </summary>
        /// <param name="index">Номер трека</param>
        /// <returns>Трек или пусто, если такого нет</returns>
        public AudioClip Track(int index)
        {
            return index >= 0 && index < _tracks.Count ? _tracks[index] : null;
        }

        #endregion Public Methods
    }
}
