// ReSharper disable InconsistentNaming
namespace IronManClient.Patches.Loot;

using System.Reflection;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;
using Utils;

internal class GetAvailableActionsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(InteractionContextHelper), nameof(InteractionContextHelper.GetAvailableActions), [typeof(GamePlayerOwner), typeof(LootItem)]);
    }

    [PatchPrefix]
    static bool Prefix(GamePlayerOwner owner, LootItem lootItem, ref AvailableInteractionState __result)
    {
        if (owner?.Player == null || !owner.Player.IsYourPlayer || lootItem is not Corpse corpse)
        {
            return true;
        }

        if (corpse.ItemOwner is not CorpseItemController corpseOwner || !CorpseStatus.IsRestrictedCorpse(corpseOwner))
        {
            return true;
        }

        __result = null;
        return false;
    }
}