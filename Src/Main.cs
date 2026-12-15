using HarmonyLib;
using JudgmentTileColor.Judgment;
using JudgmentTileColor.Settings;
using System.Reflection;
using UnityModManagerNet;

namespace JudgmentTileColor
{
    public static class Main
    {
        private static Harmony harmony;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            harmony = new Harmony(modEntry.Info.Id);
            SettingsController.Load(modEntry);

            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;
            return true;
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool enabled)
        {
            if (enabled)
            {
                harmony.PatchAll(Assembly.GetExecutingAssembly());
                JudgmentTileRuntime.ClearState();
            }
            else
            {
                JudgmentTileRuntime.ClearAndRestoreTrackColors();
                harmony.UnpatchAll(modEntry.Info.Id);
            }

            return true;
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            if (SettingsController.Draw())
            {
                JudgmentTileRuntime.ClearAndRestoreTrackColors();
            }
        }

        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            SettingsController.Settings.Save(modEntry);
        }
    }
}
