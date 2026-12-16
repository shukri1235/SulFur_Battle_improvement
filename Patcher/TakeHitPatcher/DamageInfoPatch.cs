using System;
using BattleImprove.Utils;
using HarmonyLib;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Stats;
using PerfectRandom.Sulfur.Core.Units;
using UnityEngine;

namespace BattleImprove.Patcher.TakeHitPatcher;

[HarmonyWrapSafe]
[HarmonyPatch(typeof(Unit), "ReceiveDamage", new Type[] {typeof(float), typeof(DamageSourceData), typeof(Hitmesh.Data), typeof(Vector3?)})]
public class DamageInfoPatch : AttackFeedbackPatch {
    private static void Prefix(Unit __instance, out float __state) {
        __state = __instance.GetCurrentHealth();
    }

    private static void Postfix(Unit __instance, DamageSourceData sourceData, float __state) {
        if (PluginInstance<MessageController>.Instance == null) return;
        if (!TargetCheck(sourceData, __instance)) return;

        if (Config.EnableDamageMessage.Value) {
            var damage = __state - __instance.GetCurrentHealth();
            if (damage > 0) {
                var weapon = sourceData.sourceWeapon;
                var damageLabel = sourceData.damageType.GetAsset().shortLabel;

                string type;
                if (weapon == null)
                    type = damageLabel; // no weapon, e.g. grenade
                else if (weapon.IsMelee)
                    type = weapon.weaponDefinition.displayName;
                else
                    type = damageLabel + " " + weapon.weaponDefinition.displayName;

                PluginInstance<MessageController>.Instance.OnEnemyHit(type, Convert.ToInt32(damage));
            }
        }
    }
}