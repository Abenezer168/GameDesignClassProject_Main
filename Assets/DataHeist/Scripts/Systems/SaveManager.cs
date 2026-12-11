using UnityEngine;

// Saves the player's progress and settings.
public static class SaveManager
{
    public static int GetTotalCoins()
    {
        return PlayerPrefs.GetInt("TotalCoins", 0);
    }

    // Saves coins collected during the run.
    public static void AddCoins(int amount)
    {
        PlayerPrefs.SetInt("TotalCoins", GetTotalCoins() + amount);
        PlayerPrefs.Save();
    }

    // Spends saved coins if the player has enough.
    public static bool SpendCoins(int amount)
    {
        if (GetTotalCoins() < amount)
        {
            return false;
        }
        PlayerPrefs.SetInt("TotalCoins", GetTotalCoins() - amount);
        PlayerPrefs.Save();
        return true;
    }

    public static bool HasDataShard(string level)
    {
        return PlayerPrefs.GetInt("DataShard_" + level, 0) == 1;
    }

    public static void SaveDataShard(string level)
    {
        PlayerPrefs.SetInt("DataShard_" + level, 1);
        PlayerPrefs.Save();
    }

    public static bool HasItem(string item)
    {
        return PlayerPrefs.GetInt("Item_" + item, 0) == 1;
    }

    public static void GiveItem(string item)
    {
        PlayerPrefs.SetInt("Item_" + item, 1);
        PlayerPrefs.Save();
    }

    // Removes all Shop items after a run ends.
    public static void UseUpItems()
    {
        PlayerPrefs.SetInt("Item_HealthBar", 0);
        PlayerPrefs.SetInt("Item_Shield", 0);
        PlayerPrefs.SetInt("Item_Magnet", 0);
        PlayerPrefs.SetInt("Item_Boots", 0);
        PlayerPrefs.Save();
    }

    public static void SaveGameComplete()
    {
        PlayerPrefs.SetInt("GameComplete", 1);
        PlayerPrefs.Save();
    }

    public static string GetCharacter()
    {
        return PlayerPrefs.GetString("Character", "Kai");
    }

    public static void SetCharacter(string name)
    {
        PlayerPrefs.SetString("Character", name);
        PlayerPrefs.Save();
    }

    // Cipher unlocks after Level 1, and Titan unlocks after Level 2.
    public static bool IsCharacterUnlocked(string name)
    {
        if (name == "Cipher")
        {
            return HasDataShard("Level1");
        }
        if (name == "Titan")
        {
            return HasDataShard("Level2");
        }
        return true;
    }

    public static float GetMusicVolume()
    {
        return PlayerPrefs.GetFloat("MusicVolume", 0.6f);
    }

    public static void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }

    public static float GetSoundVolume()
    {
        return PlayerPrefs.GetFloat("SoundVolume", 0.8f);
    }

    public static void SetSoundVolume(float volume)
    {
        PlayerPrefs.SetFloat("SoundVolume", volume);
        PlayerPrefs.Save();
    }
}
