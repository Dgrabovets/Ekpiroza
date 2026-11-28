using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Ekpiroza.Editor
{
    /// <summary>
    /// Собирает игру для Windows в папку Build рядом с проектом
    /// </summary>
    public static class WindowsBuild
    {
        #region Constants

        /// <summary>
        /// Путь готового exe относительно папки проекта
        /// </summary>
        const string OUTPUT_PATH = "../Build/Ekpiroza.exe";

        #endregion Constants

        #region Public Methods

        /// <summary>
        /// Собирает все сцены из Build Settings и показывает папку с игрой
        /// </summary>
        [MenuItem("Ekpiroza/Build Windows")]
        public static void Build()
        {
            var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            var path = Path.GetFullPath(OUTPUT_PATH);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = path,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });

            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("Сборка не удалась: " + report.summary.result);
                return;
            }

            EditorUtility.RevealInFinder(path);
        }

        #endregion Public Methods
    }
}
