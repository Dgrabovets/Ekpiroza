using UnityEngine;

namespace Ekpiroza
{

/// <summary>
/// Общая громкость и громкость отдельного канала
/// </summary>
public static class AudioLevels
{
    #region Public Methods

    /// <summary>
    /// Ограничивает долю единицей
    /// </summary>
    /// <param name="value">Сырое значение</param>
    /// <returns>Число от 0 до 1</returns>
    public static float Clamp(float value)
    {
        return Mathf.Clamp01(value);
    }

    /// <summary>
    /// Громкость слушателя
    /// </summary>
    /// <param name="master">Общая громкость</param>
    /// <returns>Доля для AudioListener</returns>
    public static float Listener(float master)
    {
        return Clamp(master);
    }

    /// <summary>
    /// Громкость музыки или эффектов
    /// </summary>
    /// <param name="bus">Громкость канала</param>
    /// <returns>Доля для AudioSource</returns>
    public static float Bus(float bus)
    {
        return Clamp(bus);
    }

    #endregion Public Methods
}
}
