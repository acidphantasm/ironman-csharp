// ReSharper disable InconsistentNaming
namespace IronManClient.Patches.Player;

using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using Models;
using Utils;
using SPT.Reflection.Patching;
using ProfileStatus=Utils.ProfileStatus;

internal class OnDeadPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.OnDead));
    }

    [PatchPostfix]
    static void Postfix(Player __instance)
    {
        if (__instance.Equipment?.Owner is not CorpseItemController owner)
        {
            return;
        }

        if (CorpseStatus.SyncActive && __instance.HealthController is EFT.HealthSystem.ActiveHealthController)
        {
            CorpseStatus.PublishLootCredit(owner.RootItem.Id, __instance.ProfileId);
            {
                return;
            }
        }

        if (__instance.IsYourPlayer)
        {
            return;
        }

        if (ProfileStatus.ProfileType != ProfileType.Ultimate && ProfileStatus.ProfileType != ProfileType.Hardcore)
        {
            return;
        }
        
        var victimId = __instance.Profile.ProfileId;
        var localPlayerId = Singleton<GameWorld>.Instance?.MainPlayer?.ProfileId;

        if (localPlayerId == null || CorpseStatus.CanLoot(victimId, localPlayerId))
        {
            return;
        }
        
        CorpseStatus.RestrictCorpse(owner);
    }
}