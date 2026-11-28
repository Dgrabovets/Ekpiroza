using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Ekpiroza.Editor
{
    /// <summary>
    /// Ставит иконку игры для окна и exe
    /// </summary>
    public static class GameIconSetup
    {
        #region Constants

        /// <summary>
        /// Путь выбранной иконки. Остальные варианты лежат рядом в той же папке
        /// </summary>
        const string ICON_PATH = "Assets/Art/Icons/icon-gate.png";

        #endregion Constants

        #region Public Methods

        /// <summary>
        /// Назначает иконку по умолчанию, из неё Unity делает все нужные размеры
        /// </summary>
        [MenuItem("Ekpiroza/Apply Game Icon")]
        public static void Apply()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(ICON_PATH);
            if (icon == null)
            {
                Debug.LogError("Иконка не найдена: " + ICON_PATH);
                return;
            }

            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Application);
            AssetDatabase.SaveAssets();
        }

        #endregion Public Methods
    }
}
