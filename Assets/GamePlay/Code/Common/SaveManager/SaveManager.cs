using System.Collections.Specialized;
using UnityEngine;

public class SaveManager
{
    public static void SaveInt(string key, int value) => PlayerPrefs.SetInt(key, value);
    public static void SaveFloat(string key, float value) => PlayerPrefs.SetFloat(key, value);
    public static void SaveString(string key, string value) => PlayerPrefs.SetString(key, value);
    public static void SaveBool(string key, bool value) => PlayerPrefs.SetInt(key, value ? 1 : 0);



    // Загружаем с дефолтным значением
    public static int LoadInt(string key, int defaultValue = 0) => PlayerPrefs.GetInt(key, defaultValue);
    public static float LoadFloat(string key, float defaultValue = 0f) => PlayerPrefs.GetFloat(key, defaultValue);
    public static string LoadString(string key, string defaultValue = "") => PlayerPrefs.GetString(key, defaultValue);
    public static bool LoadBool(string key, int defaultValue = 0) => PlayerPrefs.GetInt(key, defaultValue) == 1;


    // Проверка наличия ключа
    public static bool HasKey(string key) => PlayerPrefs.HasKey(key);

    // Удаление
    public static void Delete(string key) => PlayerPrefs.DeleteKey(key);
    public static void DeleteAll() => PlayerPrefs.DeleteAll();

    // Сохраняем всё (по желанию)
    public static void Save() => PlayerPrefs.Save();


}
