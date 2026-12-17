using System;
using BattleImprove.Utils;
using HarmonyLib;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Stats;
using PerfectRandom.Sulfur.Core.Units;
using PerfectRandom.Sulfur.Core.Weapons;
using UnityEngine;

namespace BattleImprove.Patcher.TakeHitPatcher;

[HarmonyWrapSafe]
[HarmonyPatch(typeof(Unit), "ReceiveDamage", new Type[] {typeof(float), typeof(DamageSourceData), typeof(Hitmesh.Data), typeof(Vector3?)})]
public class KillMessagePatch : AttackFeedbackPatch {
    private static void Postfix(Unit __instance, DamageSourceData sourceData, Hitmesh.Data hitbox, Vector3? hitPosition) {
        if (PluginInstance<MessageController>.Instance == null) return;
        if (!TargetCheck(sourceData, __instance)) return;

        if (IsAlive(__instance)) return;

        // hitPosition can be null now, so fall back to the enemy's position
        var position = hitPosition ?? __instance.transform.position;
        var distance = Vector3.Distance(StaticInstance<GameManager>.Instance.PlayerUnit.EyesPosition, position);

        // sourceWeapon is null for kills without a weapon (e.g. grenades)
        var weapon = sourceData.sourceWeapon;
        var isFarRangeWeapon = weapon != null && (weapon.holdableWeightClass is HoldableWeightClass.Rifle or HoldableWeightClass.Sniper);

        var enemyName = __instance.SourceName;
        var weaponName = weapon != null ? weapon.weaponDefinition.displayName : sourceData.damageType.GetAsset().shortLabel;
        var exp = Convert.ToString(__instance.ExperienceOnKill);

        Plugin.LoggingInfo("KillMessage: " + enemyName + " " + weaponName + " " + exp);

        // Same parts the game treats as head hits for its hit marker sound
        var part = hitbox.shapeId.part;
        var isHeadshot = part == HitboxColliders.Parts.Head || part == HitboxColliders.Parts.Eye;

        PluginInstance<MessageController>.Instance.OnEnemyKill(enemyName, weaponName, exp, isHeadshot, distance > 20 && isFarRangeWeapon);
    }

    private static bool IsAlive(Unit unit) {
        bool isAliveOrIncapacitated = unit.UnitState is UnitState.Alive or UnitState.Incapacitated;
        if (isAliveOrIncapacitated) {
            return true;
        }

        if (unit.LastDamagedBy.sourceUnit == null) return true;
        
        // If the unit is already killed, return true. used to make sure the kill feedback is only shown once
        if (AttackFeedbackPatch.KilledEnemies.Contains(unit) || !unit.LastDamagedBy.sourceUnit) return true;
        AttackFeedbackPatch.KilledEnemies.Add(unit);
        return false;
    }
}