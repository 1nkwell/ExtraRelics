using System.Reflection.Emit;
using HarmonyLib;
using ExtraRelics.Relics;
using MegaCrit.Sts2.Core.Nodes.Screens;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Runs;

namespace ExtraRelics.Patches;

[HarmonyPatch(typeof(NCardPileScreen), "OnPileContentsChanged")]
public static class FrozenEyePatches
{
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        CodeInstruction prev = null;

        foreach (CodeInstruction instr in instructions)
        {
            if (prev != null &&
                prev.opcode == OpCodes.Ldc_I4_1 &&
                (instr.opcode == OpCodes.Bne_Un || instr.opcode == OpCodes.Bne_Un_S) &&
                instr.operand is Label skipLabel)
            {
                yield return instr;

                yield return new CodeInstruction(OpCodes.Call,
                    AccessTools.Method(typeof(FrozenEyePatches), nameof(HasFrozenEye)));

                yield return new CodeInstruction(OpCodes.Brtrue, skipLabel);
            }
            else
            {
                yield return instr;
            }

            prev = instr;
        }
    }

    private static bool HasFrozenEye()
    {
        var runState = RunManager.Instance.DebugOnlyGetState();
        var player = LocalContext.GetMe(runState);
        if (player?.Relics == null)
            return false;
        foreach (var relic in player.Relics)
        {
            if (relic is FrozenEye)
            {
                return true;
            }
        }

        return false;
    }
}