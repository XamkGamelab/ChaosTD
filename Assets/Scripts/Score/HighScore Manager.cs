using UnityEngine;
using System.Collections.Generic;
using System.IO;

//AI generated because demoday deadline
[System.Serializable]
public class ScoreEntry
{
    public string name;
    public int score;
}
[System.Serializable]
public class ScoreData
{
    public List<ScoreEntry> entries = new List<ScoreEntry>();
}

public static class HighScoreManager
{
    const int MaxEntries = 10;

    static string Path => System.IO.Path.Combine(Application.persistentDataPath, "highscores.json");

    public static ScoreData Load()
    {
        if (!File.Exists(Path)) return new ScoreData();
        return JsonUtility.FromJson<ScoreData>(File.ReadAllText(Path));
    }

    public static void Save(ScoreData data)
    {
        File.WriteAllText(Path, JsonUtility.ToJson(data, true));
    }

    public static bool AddScore(string name, int score)
    {
        ScoreData data = Load();
        data.entries.Add(new ScoreEntry { name = name, score = score });
        data.entries.Sort((a, b) => b.score.CompareTo(a.score)); // suurin ensin
        if (data.entries.Count > MaxEntries)
            data.entries.RemoveRange(MaxEntries, data.entries.Count - MaxEntries);
        Save(data);
        return data.entries.Exists(e => e.name == name && e.score == score);
    }

}

public static class HighScore
{
    const string Key = "highscore";

    public static int Get()
    {
        return PlayerPrefs.GetInt(Key, 0);
    }

    // Kutsu aina kun score muuttuu
    public static void Submit(int score)
    {
        if (score > Get())
        {
            PlayerPrefs.SetInt(Key, score);
            PlayerPrefs.Save();
        }
    }
}
