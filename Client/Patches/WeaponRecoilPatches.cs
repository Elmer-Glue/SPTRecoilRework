using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTRecoilRework.Config.Settings;
using SPTRecoilRework.Helpers;
using System.Reflection;

namespace SPTRecoilRework.Patches
{
    // The weapon's roll recoil data may be shared with bots using the same weapon, so it is never
    // changed for good: scale it for the local player's calculation, then put it back.
    internal static class RollScaling
    {
        internal struct Saved
        {
            public bool Scaled;
            public float Value, Aiming, Time;
        }

        internal static Saved Apply(WeaponRecoilProcessBase process)
        {
            if (!OwnPlayer.IsCalculatingRecoil || process.ComponentType != ComponentType.Y) return default;

            bool isPistol = WeaponHelper.IsPistolCurrentlyEquipped;
            var saved = new Saved
            {
                Scaled = true,
                Value = process.CurveValueMultiply,
                Aiming = process.CurveAimingValueMultiply,
                Time = process.CurveTimeMultiply
            };

            process.CurveValueMultiply = saved.Value * (isPistol ? PistolRecoilSettings.RollMultiplier.Value : RecoilSettings.RollMultiplier.Value);
            process.CurveAimingValueMultiply = saved.Aiming * (isPistol ? PistolRecoilSettings.RollAimingMultiplier.Value : RecoilSettings.RollAimingMultiplier.Value);
            process.CurveTimeMultiply = saved.Time * (isPistol ? PistolRecoilSettings.RollTimeMultiplier.Value : RecoilSettings.RollTimeMultiplier.Value);

            return saved;
        }

        internal static void Restore(WeaponRecoilProcessBase process, Saved saved)
        {
            if (!saved.Scaled) return;

            process.CurveValueMultiply = saved.Value;
            process.CurveAimingValueMultiply = saved.Aiming;
            process.CurveTimeMultiply = saved.Time;
        }
    }

    public class RollCalculatePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(WeaponRecoilProcessBase), nameof(WeaponRecoilProcessBase.CalculateRecoil));
        }

        [PatchPrefix]
        private static void PatchPrefix(WeaponRecoilProcessBase __instance, out RollScaling.Saved __state)
        {
            __state = RollScaling.Apply(__instance);
        }

        [PatchFinalizer]
        private static void PatchFinalizer(WeaponRecoilProcessBase __instance, RollScaling.Saved __state)
        {
            RollScaling.Restore(__instance, __state);
        }
    }

    public class RollOnShootPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(WeaponRecoilProcessBase), nameof(WeaponRecoilProcessBase.OnShoot));
        }

        [PatchPrefix]
        private static void PatchPrefix(WeaponRecoilProcessBase __instance, out RollScaling.Saved __state)
        {
            __state = RollScaling.Apply(__instance);
        }

        [PatchFinalizer]
        private static void PatchFinalizer(WeaponRecoilProcessBase __instance, RollScaling.Saved __state)
        {
            RollScaling.Restore(__instance, __state);
        }
    }
}
