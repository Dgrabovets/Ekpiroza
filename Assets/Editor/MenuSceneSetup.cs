using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UIElements;

namespace Ekpiroza.Editor
{
    /// <summary>
    /// Собирает сцены меню на UI Toolkit
    /// </summary>
    public static class MenuSceneSetup
    {
        #region Constants

        /// <summary>
        /// Путь настроек панели
        /// </summary>
        const string PANEL_PATH = "Assets/Presentation/UI/EkpirozaPanelSettings.asset";

        /// <summary>
        /// Путь пустого дерева интерфейса
        /// </summary>
        const string TREE_PATH = "Assets/Presentation/UI/Empty.uxml";

        /// <summary>
        /// Путь ассета с разметкой страниц
        /// </summary>
        const string UI_TEMPLATES_PATH = "Assets/Content/UiTemplates.asset";

        /// <summary>
        /// Папка разметки страниц и их частей
        /// </summary>
        const string UI_FOLDER = "Assets/Presentation/UI";

        /// <summary>
        /// Путь ассета героев
        /// </summary>
        const string ROSTER_PATH = "Assets/Content/CharacterRoster.asset";

        /// <summary>
        /// Путь ассета текстов меню
        /// </summary>
        const string MENU_CONTENT_PATH = "Assets/Content/MenuContent.asset";

        /// <summary>
        /// Папка треков музыки
        /// </summary>
        const string TRACKS_FOLDER = "Assets/Art/Audio";

        /// <summary>
        /// Путь ассета коротких звуков
        /// </summary>
        const string UI_SOUNDS_PATH = "Assets/Content/UiSounds.asset";

        /// <summary>
        /// Папка коротких звуков
        /// </summary>
        const string UI_SOUNDS_FOLDER = "Assets/Art/Audio/Ui";

        /// <summary>
        /// Папка сцен меню
        /// </summary>
        const string SCENE_FOLDER = "Assets/Scenes";

        #endregion Constants

        #region Public Methods

        /// <summary>
        /// Перезаписывает сцены меню и ставит их в сборку
        /// </summary>
        [MenuItem("Ekpiroza/Create Menu Scenes")]
        public static void Create()
        {
            LoadOrCreatePanel();
            LoadOrCreateTemplates();
            LoadOrCreateSounds();
            AssetDatabase.SaveAssets();
            CreateScene(SCENE_FOLDER + "/Play.unity", MenuScreenEnum.Play);
            CreateScene(SCENE_FOLDER + "/AboutGame.unity", MenuScreenEnum.AboutGame);
            CreateScene(SCENE_FOLDER + "/AboutAuthor.unity", MenuScreenEnum.AboutAuthor);
            CreateScene(SCENE_FOLDER + "/Settings.unity", MenuScreenEnum.Settings);
            CreateScene(SCENE_FOLDER + "/MainMenu.unity", MenuScreenEnum.Main);
            EditorBuildSettings.scenes = new[]
            {
                Scene(SCENE_FOLDER + "/MainMenu.unity"),
                Scene(SCENE_FOLDER + "/Play.unity"),
                Scene(SCENE_FOLDER + "/AboutGame.unity"),
                Scene(SCENE_FOLDER + "/AboutAuthor.unity"),
                Scene(SCENE_FOLDER + "/Settings.unity")
            };
            GameIconSetup.Apply();
            AssetDatabase.SaveAssets();
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Создаёт или обновляет ассет с разметкой страниц
        /// </summary>
        /// <returns>Ассет разметки</returns>
        static UiTemplatesAsset LoadOrCreateTemplates()
        {
            var asset = AssetDatabase.LoadAssetAtPath<UiTemplatesAsset>(UI_TEMPLATES_PATH);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<UiTemplatesAsset>();
                AssetDatabase.CreateAsset(asset, UI_TEMPLATES_PATH);
            }

            var serialized = new SerializedObject(asset);
            Assign(serialized, "_mainMenu", "Pages/MainMenu.uxml");
            Assign(serialized, "_story", "Pages/Story.uxml");
            Assign(serialized, "_settings", "Pages/Settings.uxml");
            Assign(serialized, "_characterSelect", "Pages/CharacterSelect.uxml");
            Assign(serialized, "_characterCard", "Items/CharacterCard.uxml");
            Assign(serialized, "_voice", "Items/Voice.uxml");
            Assign(serialized, "_ledgerRow", "Items/LedgerRow.uxml");
            Assign(serialized, "_storyBlock", "Items/StoryBlock.uxml");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            return AssetDatabase.LoadAssetAtPath<UiTemplatesAsset>(UI_TEMPLATES_PATH);
        }

        /// <summary>
        /// Создаёт или обновляет ассет коротких звуков и треков и ставит звукам загрузку в память без сжатия
        /// </summary>
        static void LoadOrCreateSounds()
        {
            var asset = AssetDatabase.LoadAssetAtPath<UiSoundsAsset>(UI_SOUNDS_PATH);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<UiSoundsAsset>();
                AssetDatabase.CreateAsset(asset, UI_SOUNDS_PATH);
            }

            var serialized = new SerializedObject(asset);
            foreach (var pair in new[] { ("_hover", "hover"), ("_click", "click"), ("_back", "back"), ("_select", "select"), ("_confirm", "confirm") })
            {
                var path = UI_SOUNDS_FOLDER + "/stone_" + pair.Item2 + ".wav";
                PrepareShortClip(path);
                serialized.FindProperty(pair.Item1).objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            }

            var tracks = serialized.FindProperty("_tracks");
            var names = new[] { "hram", "veter", "lira" };
            tracks.arraySize = names.Length;
            for (var i = 0; i < names.Length; i++)
                tracks.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(TRACKS_FOLDER + "/" + names[i] + ".wav");

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        /// <summary>
        /// Короткий звук грузится сразу и без сжатия, чтобы не было задержки при нажатии
        /// </summary>
        /// <param name="path">Путь звука</param>
        static void PrepareShortClip(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (importer == null)
                return;

            var settings = importer.defaultSampleSettings;
            if (settings.loadType == AudioClipLoadType.DecompressOnLoad && settings.compressionFormat == AudioCompressionFormat.PCM)
                return;

            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.PCM;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        /// <summary>
        /// Кладёт разметку в поле ассета
        /// </summary>
        /// <param name="serialized">Ассет разметки</param>
        /// <param name="field">Имя поля</param>
        /// <param name="relativePath">Путь внутри папки разметки</param>
        static void Assign(SerializedObject serialized, string field, string relativePath)
        {
            serialized.FindProperty(field).objectReferenceValue = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UI_FOLDER + "/" + relativePath);
        }

        /// <summary>
        /// Создаёт или читает настройки панели
        /// </summary>
        static void LoadOrCreatePanel()
        {
            var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(PANEL_PATH);
            if (panel == null)
            {
                panel = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(panel, PANEL_PATH);
            }

            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.screenMatchMode = PanelScreenMatchMode.Expand;
            panel.themeStyleSheet = FindTheme();
            EditorUtility.SetDirty(panel);
        }

        /// <summary>
        /// Ищет тему App UI
        /// </summary>
        /// <returns>Тема или пусто, если пакет ещё не импортирован</returns>
        static ThemeStyleSheet FindTheme()
        {
            var guids = AssetDatabase.FindAssets("App UI t:ThemeStyleSheet");
            if (guids.Length == 0)
                return null;

            var path = AssetDatabase.GUIDToAssetPath(guids[0]);
            return AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(path);
        }

        /// <summary>
        /// Пишет одну сцену меню
        /// </summary>
        /// <param name="path">Путь сцены</param>
        /// <param name="screen">Экран на этой сцене</param>
        static void CreateScene(string path, MenuScreenEnum screen)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.05f, 0.04f, 0.03f, 1f);
            cameraObject.AddComponent<AudioListener>();

            var events = new GameObject("EventSystem");
            events.AddComponent<EventSystem>();
            events.AddComponent<InputSystemUIInputModule>();

            var ui = new GameObject("EkpirozaUI");
            var document = ui.AddComponent<UIDocument>();
            document.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PANEL_PATH);
            document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(TREE_PATH);
            var builder = ui.AddComponent<EkpirozaAppBuilder>();
            builder.uiDocument = document;
            var serialized = new SerializedObject(builder);
            serialized.FindProperty("_screen").enumValueIndex = (int)screen;
            serialized.FindProperty("_sounds").objectReferenceValue = AssetDatabase.LoadAssetAtPath<UiSoundsAsset>(UI_SOUNDS_PATH);
            serialized.FindProperty("_ui").objectReferenceValue = AssetDatabase.LoadAssetAtPath<UiTemplatesAsset>(UI_TEMPLATES_PATH);
            serialized.FindProperty("_characters").objectReferenceValue = AssetDatabase.LoadAssetAtPath<CharacterRosterAsset>(ROSTER_PATH);
            serialized.FindProperty("_menuContent").objectReferenceValue = AssetDatabase.LoadAssetAtPath<MenuContentAsset>(MENU_CONTENT_PATH);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(scene, path);
        }

        /// <summary>
        /// Включает сцену в сборку
        /// </summary>
        /// <param name="path">Путь сцены</param>
        /// <returns>Запись сборки</returns>
        static EditorBuildSettingsScene Scene(string path)
        {
            return new EditorBuildSettingsScene(path, true);
        }

        #endregion Private Methods
    }
}
