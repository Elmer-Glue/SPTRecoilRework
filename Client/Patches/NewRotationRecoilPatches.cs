using EFT.Animations;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTRecoilRework.Config.Settings;
using SPTRecoilRework.Helpers;
using System.Reflection;

namespace SPTRecoilRework.Patches
{
    // SetStableMode is inlined into its callers on 5.0, so a patch on it never runs.
    // Clear the flag just before the game reads it instead.
    public class DisableStableRecoilPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(NewRotationRecoilProcess), nameof(NewRotationRecoilProcess.CalculateRecoil));
        }

        [PatchPrefix]
        private static void PatchPrefix(NewRotationRecoilProcess __instance)
        {
            if (!GeneralSettings.AllowStableRecoil.Value && __instance.Pointer == OwnPlayer.HandRotationRecoil)
            {
                __instance.StableOn = false;
            }
        }
    }

    // The impulse added on each shot can also read the flag, and may run before the next CalculateRecoil.
    public class DisableStableRecoilOnShotPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(NewRotationRecoilProcess), nameof(NewRotationRecoilProcess.AddAccelerationLimitless));
        }

        [PatchPrefix]
        private static void PatchPrefix(NewRotationRecoilProcess __instance)
        {
            if (!GeneralSettings.AllowStableRecoil.Value && __instance.Pointer == OwnPlayer.HandRotationRecoil)
            {
                __instance.StableOn = false;
            }
        }
    }
}
