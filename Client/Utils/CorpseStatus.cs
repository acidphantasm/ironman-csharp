namespace IronManClient.Utils;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Models;

public class CorpseStatus 
{
    private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, float>> DamageByVictim = new();
    private static readonly HashSet<CorpseItemController> RestrictedCorpses = new();
    private static readonly Dictionary<string, string[]> LootCredit = new();

    public static event Action<string, string[]> CorpseCreditReady;
    public static bool SyncActive
    {
        get => CorpseCreditReady != null;
    }
    public static IReadOnlyDictionary<string, string[]> SyncedCredit
    {
        get => LootCredit;
    }

    public static void SetLootCredit(string corpseId, string[] profileIds)
    {
        LootCredit[corpseId] = profileIds;
    }

    public static void PublishLootCredit(string corpseId, string victimId)
    {
        var profileIds = Array.Empty<string>();
        if (DamageByVictim.TryRemove(victimId, out var attackerDamages))
        {
            var totalDamage = attackerDamages.Values.Sum();
            if (totalDamage > 0f)
                profileIds = attackerDamages.Where(x => x.Value / totalDamage >= 0.5f).Select(x => x.Key).ToArray();
        }

        SetLootCredit(corpseId, profileIds);
        CorpseCreditReady?.Invoke(corpseId, profileIds);
    }

    public static void RestrictCorpse(CorpseItemController owner)
    {
        RestrictedCorpses.Add(owner);
    }

    public static bool IsRestrictedCorpse(CorpseItemController owner)
    {
        if (SyncActive && LootCredit.TryGetValue(owner.RootItem.Id, out var profileIds))
        {
            var localPlayerId = Singleton<GameWorld>.Instance?.MainPlayer?.ProfileId;
            return ProfileStatus.ProfileType is ProfileType.Ultimate or ProfileType.Hardcore
                && localPlayerId != null && owner.KilledProfileID != localPlayerId && !profileIds.Contains(localPlayerId);
        }

        return RestrictedCorpses.Contains(owner);
    }

    public static void RecordDamage(string victimId, string attackerId, float damage)
    {
        var attackerDamages = DamageByVictim.GetOrAdd(victimId, _ => new ConcurrentDictionary<string, float>());
        attackerDamages.AddOrUpdate(attackerId, damage, (_, existing) => existing + damage);
    }

    public static bool CanLoot(string victimId, string looterId, float requiredShare = 0.5f)
    {
        if (!DamageByVictim.TryGetValue(victimId, out var attackerDamages))
            return false;

        var totalDamage = attackerDamages.Values.Sum();
        if (totalDamage <= 0f)
            return false;

        if (!attackerDamages.TryGetValue(looterId, out var looterDamage))
            return false;

        return looterDamage / totalDamage >= requiredShare;
    }

    public static void ClearTracker()
    {
        DamageByVictim.Clear();
        RestrictedCorpses.Clear();
        LootCredit.Clear();
    }
}
