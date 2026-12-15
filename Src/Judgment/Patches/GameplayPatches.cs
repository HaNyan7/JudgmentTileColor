using HarmonyLib;

namespace JudgmentTileColor.Judgment.Patches
{
    [HarmonyPatch(typeof(scrPlanet), "MoveToNextFloor")]
    internal static class ColorLandedFloorPatch
    {
        private static void Postfix(scrFloor floor)
        {
            if (scrController.instance != null && scrController.instance.gameworld)
            {
                JudgmentTileRuntime.RecordJudgment(floor);
            }
        }
    }

    [HarmonyPatch(typeof(ffxMoveFloorPlus), "<StartEffect>g__TweenFloor|17_0")]
    internal static class SkipMoveTrackOnJudgedFloorPatch
    {
        private static bool Prefix(scrFloor __0)
        {
            return !JudgmentTileRuntime.HasJudgmentColor(__0);
        }
    }

    [HarmonyPatch(typeof(ffxFloorAppearPlus), nameof(ffxFloorAppearPlus.StartEffect))]
    internal static class SkipAppearanceOnJudgedFloorPatch
    {
        private static bool Prefix(ffxFloorAppearPlus __instance)
        {
            return !JudgmentTileRuntime.HasJudgmentColor(__instance.floor);
        }
    }

    [HarmonyPatch(typeof(ffxFloorDisappearPlus), nameof(ffxFloorDisappearPlus.StartEffect))]
    internal static class SkipDisappearanceOnJudgedFloorPatch
    {
        private static bool Prefix(ffxFloorDisappearPlus __instance)
        {
            return !JudgmentTileRuntime.HasJudgmentColor(__instance.floor);
        }
    }

    [HarmonyPatch(typeof(scrFloor), "LateUpdate")]
    internal static class PreserveJudgmentColorPatch
    {
        private static void Postfix(scrFloor __instance)
        {
            JudgmentTileRuntime.Reapply(__instance);
        }
    }

    [HarmonyPatch(typeof(scrPlayer), nameof(scrPlayer.Init))]
    internal static class ResetColorsOnPlayerInitPatch
    {
        private static void Prefix()
        {
            JudgmentTileRuntime.ClearState();
        }
    }

    [HarmonyPatch(typeof(scrPlayer), nameof(scrPlayer.Rewind))]
    internal static class ResetColorsOnRewindPatch
    {
        private static void Prefix()
        {
            JudgmentTileRuntime.ClearAndRestoreTrackColors();
        }
    }

    [HarmonyPatch(typeof(scnGame), "OnDestroy")]
    internal static class ResetColorsOnGameEndPatch
    {
        private static void Prefix()
        {
            JudgmentTileRuntime.ClearState();
        }
    }
}
