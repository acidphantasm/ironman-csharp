namespace IronManClient.Patches.Loot;

using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using Utils;

internal class GameWorldDisposePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Dispose));
    }

    [PatchPrefix]
    static void Prefix()
    {
        CorpseStatus.ClearTracker();
    }
}