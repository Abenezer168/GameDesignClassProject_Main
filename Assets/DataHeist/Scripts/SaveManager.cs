// UnityEngine gives us PlayerPrefs, Unity's simple built-in save system.
using UnityEngine;

// SaveManager saves and loads the player's progress so it is still there after closing the game.
// It uses PlayerPrefs, which stores small values (numbers and text) under a name, called a "key".
// "static" means there is only one SaveManager for the whole game and it does not need a GameObject:
// any script can just write SaveManager.GetTotalCoins() to use it.
public static class SaveManager
{
    // ---------------- Coins ----------------

    // Gives back (returns) the total number of saved coins. "int" means a whole number.
    // PlayerPrefs.GetInt("TotalCoins", 0) reads the number saved under the key "TotalCoins";
    // if nothing has been saved yet, it gives back 0.
    public static int GetTotalCoins() { return PlayerPrefs.GetInt("TotalCoins", 0); }

    // Adds the coins from one run to the saved total. "amount" is the number passed in by the caller.
    // It reads the current total, adds the amount, and saves the result under "TotalCoins".
    public static void AddCoins(int amount) { PlayerPrefs.SetInt("TotalCoins", GetTotalCoins() + amount); }

    // Takes coins away, for example when buying in the Shop. "bool" means it gives back true or false:
    // true if the coins were spent, false if there were not enough.
    public static bool SpendCoins(int amount)
    {
        // If the saved total is smaller than the price, stop here and give back false (nothing is spent).
        if (GetTotalCoins() < amount) return false;

        // Otherwise save the new, smaller total.
        PlayerPrefs.SetInt("TotalCoins", GetTotalCoins() - amount);

        // Tell the caller that it worked.
        return true;
    }

    // ---------------- Data Shard ----------------

    // Is the Data Shard of this level saved? "level" is the level's name, for example "Level1",
    // so the key becomes "DataShard_Level1". A saved shard is stored as 1, so "== 1" gives back true or false.
    public static bool HasDataShard(string level) { return PlayerPrefs.GetInt("DataShard_" + level, 0) == 1; }

    // Saves that the Data Shard of this level was collected, by storing 1 under its key.
    public static void SaveDataShard(string level) { PlayerPrefs.SetInt("DataShard_" + level, 1); }

    // ---------------- Extra health bar (Shop) ----------------

    // How many extra health bars are waiting to be used (0 or 1). Read by the player at the start of a level.
    public static int GetExtraHealthBars() { return PlayerPrefs.GetInt("ExtraHealthBars", 0); }

    // Buys one extra health bar: the saved number goes up by 1. Called by the Shop.
    public static void AddExtraHealthBar() { PlayerPrefs.SetInt("ExtraHealthBars", GetExtraHealthBars() + 1); }

    // Uses up the extra health bar: the saved number goes back to 0.
    // Called by the GameManager when a run ends, so a bought bar only lasts one run.
    public static void RemoveExtraHealthBar() { PlayerPrefs.SetInt("ExtraHealthBars", 0); }

    // ---------------- Volume (Options) ----------------

    // The music volume from 0 (silent) to 1 (full). If nothing is saved yet, 0.6 is used.
    // GetFloat reads a number with decimals.
    public static float GetMusicVolume() { return PlayerPrefs.GetFloat("MusicVolume", 0.6f); }

    // Saves the music volume chosen with the slider in Options.
    public static void SetMusicVolume(float volume) { PlayerPrefs.SetFloat("MusicVolume", volume); }
   //Annex code
    public static bool HasShield()
{
    return PlayerPrefs.GetInt("Shield", 0) == 1;
}

public static void BuyShield()
{
    int coins = GetTotalCoins();

    if (coins >= 50)
    {
        SpendCoins(50);
        PlayerPrefs.SetInt("Shield", 1);
        PlayerPrefs.Save();
    }
}

public static void RemoveShield()
{
    PlayerPrefs.SetInt("Shield", 0);
    PlayerPrefs.Save();
}

}
