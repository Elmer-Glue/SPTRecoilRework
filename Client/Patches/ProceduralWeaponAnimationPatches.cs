using EFT;
using EFT.Animations;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTRecoilRework.Components;
using SPTRecoilRework.Config.Settings;
using SPTRecoilRework.Helpers;
using System.Reflection;
using UnityEngine;

namespace SPTRecoilRework.Patches
{
    public class CameraRecoilRotationPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.AddHandRecoilRotateToCamera));
        }

        [PatchPrefix]
        private static bool PatchPrefix()
        {
            return GeneralSettings.AllowGameCameraRecoil.Value;
        }
    }

    public class CameraLeanPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.CalculateCameraPosition));
        }

        [PatchPostfix]
        private static void PatchPostfix(ProceduralWeaponAnimation __instance)
        {
            // only write when there is a tilt to remove, so other mods' values are left alone otherwise
            if (GeneralSettings.AllowLeanCameraTilt.Value) return;

            Vector3 zero = __instance.HandsContainer.CameraRotation.Zero;
            if (zero.z == 0f) return;

            zero.z = 0f;
            __instance.HandsContainer.CameraRotation.Zero = zero;
        }
    }

    public class LerpCameraPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.LerpCamera));
        }

        [PatchPostfix]
        private static void PatchPostfix(ProceduralWeaponAnimation __instance, float dt)
        {
            CameraOffsetComponent cameraShake = CameraOffsetComponent.Local;
            if (cameraShake == null || cameraShake.IsAtRest) return;

            Vector3 slowShake = cameraShake.SlowShakeSpring.Position;
            Vector3 fastShake = cameraShake.FastShakeSpring.Position;
            Vector3 cameraRecoil = cameraShake.CameraSpring.Position;

            Vector3 cameraPosOffset = slowShake + fastShake;
            Vector3 cameraAngOffset = cameraRecoil;

            cameraPosOffset *= 0.01f;

            __instance.HandsContainer.CameraTransform.localPosition += cameraPosOffset;
            __instance.HandsContainer.CameraTransform.localEulerAngles += cameraAngOffset;
        }
    }

    public class ShootPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.Shoot));
        }

        // True while another player's shot is being processed. The game processes a shot's recoil
        // values inside Shoot, and they carry no owner of their own.
        internal static bool IsOtherPlayersShot { get; private set; }

        [PatchPrefix]
        private static void PatchPrefix(ProceduralWeaponAnimation __instance)
        {
            Player player = __instance.Shootingg?._firearmController?._player;
            IsOtherPlayersShot = player != null && !player.IsYourPlayer;
        }

        [PatchFinalizer]
        private static void PatchFinalizer()
        {
            IsOtherPlayersShot = false;
        }

        [PatchPostfix]
        private static void PatchPostfix(ProceduralWeaponAnimation __instance)
        {
            float scaleVert = 0.01f;
            float scaleHor = 0.01f;

            ShotEffector shotEffector = __instance.Shootingg;
            Player.FirearmController fc = shotEffector?._firearmController;
            if (fc == null) return;

            Player player = fc._player;
            if (player == null || !player.IsYourPlayer) return;

            RealRecoilComponent realRecoil = PlayerComponents.GetOrAdd<RealRecoilComponent>(player);
            CameraOffsetComponent cameraShake = PlayerComponents.GetOrAdd<CameraOffsetComponent>(player);

            Vector2? realRecoilDirection = null;

            if (RealRecoilSettings.EnableRealRecoil.Value == true)
            {
                bool isMounted = __instance.IsMountedState || __instance.IsBipodUsed || __instance.IsVerticalMounting;
                bool isAiming = __instance.IsAiming;

                Vector2 weaponRecoil = WeaponHelper.GetWeaponRecoilValues(fc);

                float globalVerticalMult = RealRecoilSettings.RealRecoilVerticalMult.Value;
                float globalHorizontalMult = RealRecoilSettings.RealRecoilHorizontalMult.Value;
                float verticalMult = WeaponHelper.CurrentRecoilMult.y;
                float horizontalMult = WeaponHelper.CurrentRecoilMult.x;
                float mountedMult = isMounted ? RealRecoilSettings.RealRecoilMountedMult.Value : 1f;
                float aimingMult = isAiming ? RealRecoilSettings.RealRecoilAimingMult.Value : 1f;
                float stanceMult = Util.GetStanceMultiplier(player.Pose);

                if (DebugLogger.IsEnabled) DebugLogger.LogInfo($"vertical mult: {verticalMult}, horizontal mult: {horizontalMult}");

                float recoilVertical = weaponRecoil.y * scaleVert * stanceMult * mountedMult * aimingMult * verticalMult * globalVerticalMult;
                float recoilHorizontal = weaponRecoil.x * scaleHor * stanceMult * mountedMult * aimingMult * horizontalMult * globalHorizontalMult;

                realRecoilDirection = realRecoil.ApplyRecoil(recoilVertical, recoilHorizontal);
            }

            if (AdditionalCameraRecoilSettings.EnableAdditionalCameraRecoil.Value == true)
            {
                bool isUsingIrons = WeaponHelper.IsUsingIrons(__instance);
                float intensity = isUsingIrons ? AdditionalCameraRecoilSettings.AdditionalRecoilIronsMult.Value : AdditionalCameraRecoilSettings.AdditionalRecoilOpticsMult.Value;

                if (DebugLogger.IsEnabled) DebugLogger.LogInfo($"isUsingIrons: {isUsingIrons}");

                if (realRecoilDirection == null)
                {
                    cameraShake.DoRecoilShake(null, intensity);
                }
                else
                {
                    cameraShake.DoRecoilShake(realRecoilDirection, intensity);
                }
            }
        }
    }
}
