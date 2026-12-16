using System;
using System.Linq;
using BattleImprove.Utils;
using HarmonyLib;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Stats;
using PerfectRandom.Sulfur.Core.Units;
using UnityEngine;

namespace BattleImprove.Patcher.TakeHitPatcher;

[HarmonyWrapSafe]
[HarmonyPatch(typeof(Unit), "ReceiveDamage", new Type[] {typeof(float), typeof(DamageSourceData), typeof(Hitmesh.Data), typeof(Vector3?)})]
public class SoundPatch : AttackFeedbackPatch {
    private static PluginData.AttackFeedback data;

    private static void Postfix(Unit __instance, DamageSourceData sourceData, Hitmesh.Data hitbox, Vector3? hitPosition) {
        if (PluginInstance<HitSoundEffect>.Instance == null) return;
        data ??= DataManager.AttackFeedbackData;

        if (!TargetCheck(sourceData, __instance)) return;

        var target = __instance as Npc;
        if (target == null) return;

        if (target.UnitState == UnitState.Dead) return;
        if (!AttackFeedbackPatch.Enemies.Contains(target)) return;

        var player = StaticInstance<GameManager>.Instance.PlayerUnit;
        var distance = Vector3.Distance(player.EyesPosition, target.transform.position);

        // hitPosition can be null now, so fall back to the enemy's position
        var position = hitPosition ?? target.transform.position;

        // Same parts the game treats as head hits for its hit marker sound
        var part = hitbox.shapeId.part;
        var isHeadshot = part == HitboxColliders.Parts.Head || part == HitboxColliders.Parts.Eye;

        if (sourceData.damageType == DamageTypes.Critical || isHeadshot) {
            var soundPosition = Vector3.LerpUnclamped(player.transform.position, position, data.indicatorDistanceHeadShoot);
            PluginInstance<HitSoundEffect>.Instance.PlayHitSound(soundPosition, true, volume: data.indicatorVolume);
        }
        else {
            if (distance < 20) {
                var soundPosition = Vector3.LerpUnclamped(player.transform.position, position, data.indicatorDistance);
                PluginInstance<HitSoundEffect>.Instance.PlayHitSound(soundPosition, false, volume: data.indicatorVolume);
            } else {
                var soundPosition = Vector3.LerpUnclamped(player.transform.position, position, data.indicatorDistanceFar);
                PluginInstance<HitSoundEffect>.Instance.PlayHitSound(soundPosition, false, true, volume: data.indicatorVolume);
            }
        }
    }
}