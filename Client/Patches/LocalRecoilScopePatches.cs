using EFT.Animations.NewRecoil;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTRecoilRework.Helpers;
using System.Reflection;

namespace SPTRecoilRework.Patches
{
    // Marks the stretches of game code that calculate the local player's recoil. The recoil values
    // processed inside them carry no owner of their own. ShootPatch does the same for Shoot.
    public class FixedUpdateScopePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(NewRecoilShotEffect), nameof(NewRecoilShotEffect.FixedUpdate));
        }

        [PatchPrefix]
        private static void PatchPrefix(NewRecoilShotEffect __instance, out bool __state)
        {
            __state = OwnPlayer.IsCalculatingRecoil;
            // with no owner to go by, keep whatever the surrounding call established
            EFT.Player player = __instance._firearmController?._player;
            if (player != null) OwnPlayer.IsCalculatingRecoil = player.IsYourPlayer;
        }

        [PatchFinalizer]
        private static void PatchFinalizer(bool __state)
        {
            OwnPlayer.IsCalculatingRecoil = __state;
        }
    }

    public class AddRecoilForceScopePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(NewRecoilShotEffect), nameof(NewRecoilShotEffect.AddRecoilForce));
        }

        [PatchPrefix]
        private static void PatchPrefix(NewRecoilShotEffect __instance, out bool __state)
        {
            __state = OwnPlayer.IsCalculatingRecoil;
            // with no owner to go by, keep whatever the surrounding call established
            EFT.Player player = __instance._firearmController?._player;
            if (player != null) OwnPlayer.IsCalculatingRecoil = player.IsYourPlayer;
        }

        [PatchFinalizer]
        private static void PatchFinalizer(bool __state)
        {
            OwnPlayer.IsCalculatingRecoil = __state;
        }
    }
}
