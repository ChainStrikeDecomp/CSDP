using UnityEngine;

/**
 * This class is a PLACEHOLDER. DO NOT ATTEMPT TO DECOMP THIS CLASS.
 * This class belongs to a paid asset (CodeStage's anti-cheat) so the class here is a placeholder
 * without functionality to facilitate decomps.
 */
public static class ObscuredPrefs
{
    public static void SetString(string key, string value)
    {
        PlayerPrefs.SetString(key, value);
    }

    public static string GetString(string key)
    {
        return PlayerPrefs.GetString(key);
    }

    public static string GetString_1(string key, string defaultValue)
    {
        return PlayerPrefs.GetString(key, defaultValue);
    }

    public static bool HasKey(string key)
    {
        return PlayerPrefs.HasKey(key);
    }

    public static void DeleteKey(string key)
    {
        PlayerPrefs.DeleteKey(key);
    }

}
