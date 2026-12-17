using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Units;

namespace BattleImprove.Transpiler;

// Lets bullets pass through dead bodies (game 1.1.0).
// Bullet hits are worked out in a Burst job (ProjectileSystem.ProcessProjectileHitsJob), which Harmony can't patch.
// But the job only counts a hit on an NPC if that NPC's entry in instIDToUnitData has a hitbox index.
// With hitboxIndex = -1 the job finds no body part, ignores the hit, and the bullet keeps flying.
// FixedUpdate fills in those hitbox indexes just before it starts the job, so we add one call right after that:
// it sets hitboxIndex = -1 for every dead NPC. The corpse's collider is untouched, so it still lies on the floor.
public class RemoveDeadBodyCollisionTranspiler {
    private static bool loggedError;

    [HarmonyTranspiler, HarmonyPatch(typeof(ProjectileSystem), "FixedUpdate")]
    private static IEnumerable<CodeInstruction> FixedUpdateTranspiler(IEnumerable<CodeInstruction> instructions) {
        // Anchor: the first "this._hitEffects.Clear()" in FixedUpdate. It comes right after the hitbox loop
        // and before the hits job is created. Matched by field name, not by position, so small game changes don't break it.
        var matcher = new CodeMatcher(instructions).MatchStartForward(
            new CodeMatch(OpCodes.Ldarg_0),
            new CodeMatch(i => (i.opcode == OpCodes.Ldflda || i.opcode == OpCodes.Ldfld)
                               && i.operand is FieldInfo field && field.Name == "_hitEffects"));

        if (matcher.IsInvalid) {
            // Don't throw: a failed patch would stop the whole mod from loading. Just skip this feature.
            Plugin.LoggingInfo("Dead body collision: couldn't find the spot in ProjectileSystem.FixedUpdate, feature skipped.");
            return matcher.InstructionEnumeration();
        }

        // Insert "HideDeadBodies(this);" before that line (keeping any jump labels on the first new instruction)
        matcher.Insert(
            new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(matcher.Instruction),
            CodeInstruction.Call(typeof(RemoveDeadBodyCollisionTranspiler), nameof(HideDeadBodies)));

        Plugin.LoggingInfo("Dead body collision: transpiler applied.", true);
        return matcher.InstructionEnumeration();
    }

    // Public so the patched game method is allowed to call it
    public static void HideDeadBodies(ProjectileSystem system) {
        try {
            var npcs = system.npcMapping;
            for (var i = 0; i < npcs.Count; i++) {
                var npc = npcs[i];
                // Only fully dead NPCs. Incapacitated (downed) enemies should still take hits.
                if (npc == null || npc.UnitState != UnitState.Dead || npc.hitmeshCollider == null) continue;

                var id = npc.hitmeshCollider.GetInstanceID();
                if (!system.instIDToUnitData.TryGetValue(id, out var data) || data.hitboxIndex == -1) continue;

                data.hitboxIndex = -1;
                system.instIDToUnitData[id] = data;
            }
        } catch (Exception e) {
            // This runs inside the game's bullet update, so never let an error escape. Log it once.
            if (loggedError) return;
            loggedError = true;
            Plugin.LoggingInfo("Dead body collision error: " + e);
        }
    }
}
