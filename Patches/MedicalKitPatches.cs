using HarmonyLib;
using ExtraRelics.Relics;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace ExtraRelics.Patches;

[HarmonyPatch(typeof(CardModel), nameof(CardModel.CanPlay),
    [typeof(UnplayableReason), typeof(AbstractModel)],
    [ArgumentType.Out, ArgumentType.Out])]
public static class MedicalKitPatches
{
    [HarmonyPostfix]
    private static void CanPlayPostfix(CardModel __instance, ref bool __result)
    {
        if (__result ||
            __instance.Type != CardType.Status ||
            __instance.CombatState == null ||
            __instance.Owner?.Relics == null)
        {
            return;
        }

        bool hasMedicalKit = false;
        foreach (var relic in __instance.Owner.Relics)
        {
            if (relic is MedicalKit)
            {
                hasMedicalKit = true;
                break;
            }
        }

        if (!hasMedicalKit)
            return;

        if (!__instance.Owner.PlayerCombatState.HasEnoughResourcesFor(__instance, out _))
            return;

        __result = __instance.TargetType switch
        {
            TargetType.None => true,
            TargetType.AnyEnemy => __instance.CombatState.HittableEnemies.Count > 0,
            TargetType.AnyAlly => __instance.CombatState.PlayerCreatures.Count > 1,
            TargetType.Self => __instance.Owner.Creature.IsAlive,
            _ => false
        };
    }
}