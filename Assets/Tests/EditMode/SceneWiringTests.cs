using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Ekpiroza
{
    /// <summary>
    /// Проверяет, что в каждой сцене меню заполнены ссылки сборщика приложения
    /// </summary>
    public sealed class SceneWiringTests
    {
        #region Fields

        /// <summary>
        /// Сцены меню и экран, который открывает каждая
        /// </summary>
        static readonly (string Path, MenuScreenEnum Screen)[] SCENES =
        {
            ("Assets/Scenes/MainMenu.unity", MenuScreenEnum.Main),
            ("Assets/Scenes/Play.unity", MenuScreenEnum.Play),
            ("Assets/Scenes/AboutGame.unity", MenuScreenEnum.AboutGame),
            ("Assets/Scenes/AboutAuthor.unity", MenuScreenEnum.AboutAuthor),
            ("Assets/Scenes/Settings.unity", MenuScreenEnum.Settings)
        };

        #endregion Fields

        #region Public Methods

        /// <summary>
        /// У сборщика приложения в каждой сцене верный экран, разметка и ассеты содержимого
        /// </summary>
        [Test]
        public void EveryMenuSceneHasItsScreenAndAssets()
        {
            foreach (var entry in SCENES)
            {
                var scene = EditorSceneManager.OpenScene(entry.Path, OpenSceneMode.Additive);
                try
                {
                    var builder = Object.FindFirstObjectByType<EkpirozaAppBuilder>();
                    Assert.IsNotNull(builder, entry.Path);
                    var serialized = new SerializedObject(builder);
                    Assert.AreEqual((int)entry.Screen, serialized.FindProperty("_screen").enumValueIndex, entry.Path);
                    var document = builder.GetComponent<UIDocument>();
                    Assert.IsNotNull(document, entry.Path);
                    Assert.IsNotNull(document.panelSettings, entry.Path);
                    Assert.IsNotNull(document.visualTreeAsset, entry.Path);
                    Assert.IsNotNull(serialized.FindProperty("_sounds").objectReferenceValue, entry.Path);
                    Assert.IsNotNull(serialized.FindProperty("_ui").objectReferenceValue, entry.Path);
                    Assert.IsNotNull(serialized.FindProperty("_characters").objectReferenceValue, entry.Path);
                    Assert.IsNotNull(serialized.FindProperty("_menuContent").objectReferenceValue, entry.Path);
                }
                finally
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
        }

        #endregion Public Methods
    }
}
