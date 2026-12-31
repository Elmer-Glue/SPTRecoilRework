using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTRecoilRework.Helpers;
using System.Reflection;

namespace SPTRecoilRework.Patches
{
    // The 4.1 version replaced ShiftWeaponRoot with a copy of the game's method. The method has
    // changed on 5.0 (new isLeftHandUsing argument), so only change the one input the mod needs
    // and let the game's own code run: pistols are treated as not aiming.
    public class ShiftWeaponRootPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(PlayerBones), nameof(PlayerBones.ShiftWeaponRoot));
        }

        [PatchPrefix]
        private static void PatchPrefix(PlayerBones __instance, ref bool isAiming)
        {
            if (WeaponHelper.IsPistolCurrentlyEquipped && OwnPlayer.Is(__instance.Player))
            {
                isAiming = false;
            }
        }
    }
}
