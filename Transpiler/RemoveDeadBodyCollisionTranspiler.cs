namespace BattleImprove.Transpiler;

// Parked for version 1.1.0: the old transpilers targeted Projectile.HandleHit and
// ProjectileSystem.ProcessSortedHits, which no longer exist (bullet hits now run in a Burst job).
// The class stays empty so Plugin.cs still compiles; PatchAll on an empty class patches nothing.
// The old code is in git history. Will do the fix later :P
public class RemoveDeadBodyCollisionTranspiler {
}