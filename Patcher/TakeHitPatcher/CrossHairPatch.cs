using System;
using BattleImprove.Utils;
using HarmonyLib;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Units;
using UnityEngine;

namespace BattleImprove.Patcher.TakeHitPatcher;
[HarmonyWrapSafe]
[HarmonyPatch(typeof(Unit), "ReceiveDamage", new Type[] {typeof(float), typeof(DamageSourceData), typeof(Hitmesh.Data), typeof(Vector3?)})]
public class CrossHairPatch : AttackFeedbackPatch {
    private static void Prefix(Unit __instance, out bool __state) {
        __state = __instance.UnitState is UnitState.Alive or UnitState.Incapacitated;
    }

    private static void Postfix(Unit __instance, DamageSourceData sourceData, bool __state) {
        if (PluginInstance<xCrossHair>.Instance == null) return;
        if (!TargetCheck(sourceData, __instance)) return;
        if (!__state) return;

        PlayHitAnimation(__instance);
    }
    
    private static bool PlayHitAnimation(Unit unit) {
        bool isAliveOrIncapacitated = unit.UnitState is UnitState.Alive or UnitState.Incapacitated;
        bool isXCrossHairEnabled = Config.EnableXCrossHair.Value;
        
        if (isXCrossHairEnabled && isAliveOrIncapacitated) {
            PluginInstance<xCrossHair>.Instance.StartTrigger("Hit");
        } else {
            PluginInstance<xCrossHair>.Instance.StartTrigger("Kill");
        }

        return isAliveOrIncapacitated;
    }
}