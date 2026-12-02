using UnityEngine;

// Saves the player's progress with PlayerPrefs (Unity's simple save system), so it is kept after closing the game.
// "static": any script can use it directly, for example SaveManager.GetTotalCoins().
public static class SaveManager
{
    // ---------- Coins ----------

    public static int GetTotalCoins() { return PlayerPrefs.GetInt("TotalCoins", 0); }

    public static void AddCoins(int amount) { PlayerPrefs.SetInt("TotalCoins", GetTotalCoins() + amount); }

    // Pays coins. Returns false (and pays nothing) if there are not enough.
    public static bool SpendCoins(int amount)
    {
        if (GetTotalCoins() < amount) return false;
        PlayerPrefs.SetInt("TotalCoins", GetTotalCoins() - amount);
        return true;
    }

    // ---------- Data Shard (one per level, for example "DataShard_Level1") ----------

    public static bool HasDataShard(string level) { return PlayerPrefs.GetInt("DataShard_" + level, 0) == 1; }

    public static void SaveDataShard(string level) { PlayerPrefs.SetInt("DataShard_" + level, 1); }

    // ---------- Shop items (each one lasts for one run) ----------
    // The items are "HealthBar", "Shield", "Magnet" and "Boots". 1 = bought, 0 = not bought.

    public static bool HasItem(string item) { return PlayerPrefs.GetInt("Item_" + item, 0) == 1; }

    public static void GiveItem(string item) { PlayerPrefs.SetInt("Item_" + item, 1); }

    // Called when a run ends: everything bought in the Shop is used up.
    public static void UseUpItems()
    {
        PlayerPrefs.SetInt("Item_HealthBar", 0);
        PlayerPrefs.SetInt("Item_Shield", 0);
        PlayerPrefs.SetInt("Item_Magnet", 0);
        PlayerPrefs.SetInt("Item_Boots", 0);
    }

    // ---------- Volume (0 to 1) ----------

    public static float GetMusicVolume() { return PlayerPrefs.GetFloat("MusicVolume", 0.6f); }

    public static void SetMusicVolume(float volume) { PlayerPrefs.SetFloat("MusicVolume", volume); }

    public static float GetSoundVolume() { return PlayerPrefs.GetFloat("SoundVolume", 0.8f); }

    public static void SetSoundVolume(float volume) { PlayerPrefs.SetFloat("SoundVolume", volume); }
}
