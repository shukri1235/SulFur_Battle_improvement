using System;

namespace BattleImprove.Utils;

public static class SaveManager {
    public const string SaveFileName = "BattleImproveSaveData";

    public static void LoadSaveFile() {
        try {
            if (ES3.FileExists(SaveFileName)) {
                LoadAll();
            } else {
                Plugin.LoggingInfo("Save data not found, creating new one...");
                LoadDefaults();
                Plugin.LoggingInfo("Save data created!");
            }
        } catch (Exception e) {
            // No rethrow here: that would stop the plugin's startup (no menu, no loot helper)
            Plugin.LoggingInfo("Failed to load save data, creating new one... " + e.Message);
            LoadDefaults();
        }
    }

    private static void LoadAll() {
        DataManager.VersionData = LoadKey("Version", new PluginData.Version());
        DataManager.AttackFeedbackData = LoadKey("AttackFeedback", new PluginData.AttackFeedback());
        DataManager.DeadProtectionData = LoadKey("DeadProtection", new PluginData.DeadProtection());
    }

    // Loads one part of the save file. If that part can't be read (for example it was saved
    // by an older build of the mod), use the defaults for just that part instead of failing everything.
    private static T LoadKey<T>(string key, T defaultValue) {
        try {
            return ES3.Load(key, SaveFileName, defaultValue);
        } catch (Exception e) {
            Plugin.LoggingInfo("Couldn't load " + key + " from the save file, using defaults: " + e.Message);
            return defaultValue;
        }
    }

    public static void SaveAll() {
        SaveVersionData();
        SaveAttackMessageData();
        SaveDeadProtectionData();
    }

    public static void SaveVersionData() {
        ES3.Save("Version", DataManager.VersionData, SaveFileName);
    }

    public static void SaveAttackMessageData() {
        ES3.Save("AttackFeedback", DataManager.AttackFeedbackData, SaveFileName);
    }

    public static void SaveDeadProtectionData(bool reset = false) {
        ES3.Save("DeadProtection", DataManager.DeadProtectionData, SaveFileName);
    }

    private static void LoadDefaults() {
        ES3.Save("Version", new PluginData.Version(), SaveFileName);
        ES3.Save("AttackFeedback", new PluginData.AttackFeedback(), SaveFileName);
        ES3.Save("DeadProtection", new PluginData.DeadProtection(), SaveFileName);
        LoadAll();
    }
}