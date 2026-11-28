using UnityEngine;

namespace Ekpiroza
{
    /// <summary>
    /// Музыка меню и короткие звуки интерфейса: два канала громкости
    /// </summary>
    public sealed class MenuBackdrop : MonoBehaviour, IUiSound
    {
        #region Fields

        /// <summary>
        /// Музыка
        /// </summary>
        AudioSource _music;

        /// <summary>
        /// Короткие звуки интерфейса
        /// </summary>
        AudioSource _effects;

        /// <summary>
        /// Короткие звуки и треки музыки
        /// </summary>
        UiSoundsAsset _sounds;

        /// <summary>
        /// Когда в прошлый раз играл короткий звук
        /// </summary>
        float _lastSoundTime;

        /// <summary>
        /// Громкость эффектов от 0 до 1, хранится отдельно от музыки
        /// </summary>
        float _effectsVolume = 1f;

        /// <summary>
        /// Играют ли короткие звуки кнопок
        /// </summary>
        bool _uiSounds = true;

        #endregion Fields

        #region Properties

        /// <summary>
        /// Общий фон меню, один на все сцены
        /// </summary>
        public static MenuBackdrop Instance { get; private set; }

        /// <inheritdoc cref="IUiSound.HasMusic"/>
        public bool HasMusic => _sounds != null && _sounds.Track(0) != null;

        #endregion Properties

        #region Public Methods

        /// <summary>
        /// Создаёт фон, если его ещё нет
        /// </summary>
        /// <param name="sounds">Короткие звуки интерфейса и треки музыки</param>
        public static void Ensure(UiSoundsAsset sounds)
        {
            if (Instance != null)
                return;

            var host = new GameObject("MenuBackdrop");
            var backdrop = host.AddComponent<MenuBackdrop>();
            backdrop._sounds = sounds;
        }

        /// <summary>
        /// Ставит общую громкость, музыку и эффекты на свои источники
        /// </summary>
        /// <param name="master">Общая громкость от 0 до 1</param>
        /// <param name="music">Громкость музыки от 0 до 1</param>
        /// <param name="effects">Громкость эффектов от 0 до 1</param>
        public void ApplyVolumes(float master, float music, float effects)
        {
            AudioListener.volume = Mathf.Clamp01(master);
            if (_music != null)
                _music.volume = Mathf.Clamp01(music);

            _effectsVolume = Mathf.Clamp01(effects);
            if (_effects != null)
                _effects.volume = _effectsVolume;
        }

        /// <summary>
        /// Выбирает трек музыки и включает или выключает звуки кнопок
        /// </summary>
        /// <param name="track">Номер трека</param>
        /// <param name="uiSounds">Играют ли короткие звуки кнопок</param>
        public void ApplyPreferences(int track, bool uiSounds)
        {
            _uiSounds = uiSounds;
            if (_sounds == null || _music == null)
                return;

            var clip = _sounds.Track(track);
            if (clip == null || _music.clip == clip && _music.isPlaying)
                return;

            _music.clip = clip;
            _music.Play();
        }

        /// <inheritdoc cref="IUiSound.Play"/>
        public void Play(UiSoundEnum kind)
        {
            if (!_uiSounds || _effects == null || _sounds == null)
                return;

            var clip = _sounds.Clip(kind);
            if (clip == null)
                return;

            var sinceLast = Time.unscaledTime - _lastSoundTime;
            if (sinceLast < 0.04f || kind == UiSoundEnum.Hover && sinceLast < 0.15f)
                return;

            _lastSoundTime = Time.unscaledTime;
            _effects.Stop();
            _effects.volume = _effectsVolume;
            _effects.clip = clip;
            _effects.Play();
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Готовит два канала громкости
        /// </summary>
        void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _music = gameObject.AddComponent<AudioSource>();
            _music.loop = true;
            _music.playOnAwake = false;
            _effects = gameObject.AddComponent<AudioSource>();
            _effects.playOnAwake = false;
        }

        /// <summary>
        /// Снимает ссылку, когда объект уничтожают
        /// </summary>
        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        #endregion Private Methods
    }
}
