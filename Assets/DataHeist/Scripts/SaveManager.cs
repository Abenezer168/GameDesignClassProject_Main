using UnityEngine;

// Saves the player's progress with PlayerPrefs (Unity's simple save system), so it is kept after closing the game.
// PlayerPrefs.Save() writes each change to disk right away, so nothing is lost if the game is closed suddenly.
// "static": any script can use it directly, for example SaveManager.GetTotalCoins().
public static class SaveManager
{
    // Returns the coins saved so far.
    public static int GetTotalCoins()
    {
        return PlayerPrefs.GetInt("TotalCoins", 0);
    }

    // Adds coins from a finished run.
    public static void AddCoins(int amount)
    {
        PlayerPrefs.SetInt("TotalCoins", GetTotalCoins() + amount);
        PlayerPrefs.Save();
    }

    // Pays coins. Returns false (and pays nothing) if there are not enough.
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

    // True if the Data Shard of this level was collected.
    public static bool HasDataShard(string level)
    {
        return PlayerPrefs.GetInt("DataShard_" + level, 0) == 1;
    }

    // Saves the Data Shard of a finished level.
    public static void SaveDataShard(string level)
    {
        PlayerPrefs.SetInt("DataShard_" + level, 1);
        PlayerPrefs.Save();
    }

    // True if this Shop item was bought for the next run.
    public static bool HasItem(string item)
    {
        return PlayerPrefs.GetInt("Item_" + item, 0) == 1;
    }

    // Saves a Shop item the player just bought.
    public static void GiveItem(string item)
    {
        PlayerPrefs.SetInt("Item_" + item, 1);
        PlayerPrefs.Save();
    }

    // Called when a run ends: everything bought in the Shop is used up.
    public static void UseUpItems()
    {
        PlayerPrefs.SetInt("Item_HealthBar", 0);
        PlayerPrefs.SetInt("Item_Shield", 0);
        PlayerPrefs.SetInt("Item_Magnet", 0);
        PlayerPrefs.SetInt("Item_Boots", 0);
        PlayerPrefs.Save();
    }

    // Saves that the whole game was finished.
    public static void SaveGameComplete()
    {
        PlayerPrefs.SetInt("GameComplete", 1);
        PlayerPrefs.Save();
    }

    // Returns the character picked on the character page.
    public static string GetCharacter()
    {
        return PlayerPrefs.GetString("Character", "Kai");
    }

    // Saves the picked character.
    public static void SetCharacter(string name)
    {
        PlayerPrefs.SetString("Character", name);
        PlayerPrefs.Save();
    }

    // Kai is free from the start. Cipher unlocks after Level 1, Titan after Level 2.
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

    // Music volume, from 0 to 1.
    public static float GetMusicVolume()
    {
        return PlayerPrefs.GetFloat("MusicVolume", 0.6f);
    }

    // Saves the music volume.
    public static void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }

    // Sound effects volume, from 0 to 1.
    public static float GetSoundVolume()
    {
        return PlayerPrefs.GetFloat("SoundVolume", 0.8f);
    }

    // Saves the sound effects volume.
    public static void SetSoundVolume(float volume)
    {
        PlayerPrefs.SetFloat("SoundVolume", volume);
        PlayerPrefs.Save();
    }
}
