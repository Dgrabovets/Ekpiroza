using UnityEngine;
using UnityEngine.Video;

namespace Ekpiroza
{

/// <summary>
/// Зацикленное видео за меню и два звуковых канала: музыка и эффекты
/// </summary>
public sealed class MenuBackdrop : MonoBehaviour
{
    #region Constants

    /// <summary>
    /// Ролики меню по порядку, если первый не импортировался
    /// </summary>
    static readonly string[] ClipPaths =
    {
        "Videos/2dMainMenuBackgoundVideo",
        "Videos/1stMainMenuBackgoundVideo",
        "Videos/3dMainMenuBackgoundVideo",
        "Videos/4thMainMenuBackgoundVideo"
    };

    #endregion Constants

    #region Fields

    /// <summary>
    /// Проигрыватель ролика
    /// </summary>
    VideoPlayer _player;

    /// <summary>
    /// Музыка и звук ролика
    /// </summary>
    AudioSource _music;

    /// <summary>
    /// Короткие звуки интерфейса
    /// </summary>
    AudioSource _effects;

    /// <summary>
    /// Щелчок, когда двигают громкость эффектов
    /// </summary>
    AudioClip _click;

    /// <summary>
    /// Когда в прошлый раз играл щелчок
    /// </summary>
    float _lastClickTime;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Живой фон, один на все сцены меню
    /// </summary>
    public static MenuBackdrop Instance { get; private set; }

    /// <summary>
    /// Кадр ролика для интерфейса
    /// </summary>
    public static RenderTexture Texture { get; private set; }

    /// <summary>
    /// Запасная картинка, пока ролик не дал первый кадр
    /// </summary>
    public static Texture2D Still { get; private set; }

    /// <summary>
    /// Ролик уже крутится
    /// </summary>
    public bool IsPlaying => _player != null && _player.isPlaying;

    /// <summary>
    /// Текущий кадр ролика или -1
    /// </summary>
    public long Frame => _player == null ? -1L : _player.frame;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Создаёт фон, если его ещё нет
    /// </summary>
    public static void Ensure()
    {
        if (Instance != null)
            return;

        var host = new GameObject("MenuBackdrop");
        host.AddComponent<MenuBackdrop>();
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

        if (_effects != null)
            _effects.volume = Mathf.Clamp01(effects);
    }

    /// <summary>
    /// Короткий щелчок через канал эффектов, не чаще чем раз в десятую секунды
    /// </summary>
    public void PlayEffect()
    {
        if (_effects == null || _click == null)
            return;

        if (Time.unscaledTime - _lastClickTime < 0.12f)
            return;

        _lastClickTime = Time.unscaledTime;
        _effects.PlayOneShot(_click);
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Включает ролик по кругу и два канала громкости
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
        Still = Resources.Load<Texture2D>("Photos/MainMenuBackgroundImage#1");

        _music = gameObject.AddComponent<AudioSource>();
        _music.loop = true;
        _music.playOnAwake = false;
        _effects = gameObject.AddComponent<AudioSource>();
        _effects.playOnAwake = false;
        _click = CreateClick();

        var clip = LoadClip();
        Texture = new RenderTexture(1920, 1080, 0);
        _player = gameObject.AddComponent<VideoPlayer>();
        _player.playOnAwake = false;
        _player.isLooping = true;
        _player.renderMode = VideoRenderMode.RenderTexture;
        _player.targetTexture = Texture;
        _player.audioOutputMode = VideoAudioOutputMode.AudioSource;
        _player.clip = clip;
        _player.errorReceived += (_, message) => Debug.LogWarning("Ролик меню: " + message);
        _player.prepareCompleted += OnVideoReady;
    }

    /// <summary>
    /// Готовит клип с диска, если файл на месте
    /// </summary>
    void Start()
    {
        if (_player == null)
            return;

        var path = System.IO.Path.Combine(Application.dataPath, "Ekpiroza/Resources/Videos/2dMainMenuBackgoundVideo.mp4");
        if (System.IO.File.Exists(path))
        {
            _player.source = VideoSource.Url;
            _player.url = new System.Uri(path).AbsoluteUri;
        }

        _player.isLooping = true;
        _player.Prepare();
    }

    /// <summary>
    /// Снова включает ролик, если проигрыватель остановился
    /// </summary>
    void Update()
    {
        if (_player == null || !_player.isPrepared || _player.isPlaying)
            return;

        _player.isLooping = true;
        _player.Play();
    }

    /// <summary>
    /// Включает звук ролика в канал музыки и запускает круг
    /// </summary>
    /// <param name="player">Готовый проигрыватель</param>
    void OnVideoReady(VideoPlayer player)
    {
        if (player.audioTrackCount > 0)
        {
            player.controlledAudioTrackCount = 1;
            player.EnableAudioTrack(0, true);
            player.SetTargetAudioSource(0, _music);
        }

        player.isLooping = true;
        player.Play();
    }

    /// <summary>
    /// Снимает ссылку, когда объект уничтожают
    /// </summary>
    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>
    /// Берёт первый ролик, который Unity смогла загрузить
    /// </summary>
    /// <returns>Ролик или пусто</returns>
    static VideoClip LoadClip()
    {
        foreach (var path in ClipPaths)
        {
            var clip = Resources.Load<VideoClip>(path);
            if (clip != null)
                return clip;
        }

        return null;
    }

    /// <summary>
    /// Короткий щелчок, чтобы ползунок эффектов было слышно
    /// </summary>
    /// <returns>Звук щелчка</returns>
    static AudioClip CreateClick()
    {
        const int sampleRate = 44100;
        var length = Mathf.CeilToInt(sampleRate * 0.06f);
        var clip = AudioClip.Create("MenuClick", length, 1, sampleRate, false);
        var samples = new float[length];
        for (var i = 0; i < length; i++)
        {
            var t = i / (float)sampleRate;
            var envelope = Mathf.Exp(-t * 48f);
            samples[i] = Mathf.Sin(2f * Mathf.PI * 1400f * t) * envelope * 0.35f;
        }

        clip.SetData(samples, 0);
        return clip;
    }

    #endregion Private Methods
}
}
