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
        private static bool PatchPrefix(ProceduralWeaponAnimation __instance, float deltaTime)
        {
            return false;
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
            Vector3 zero = __instance.HandsContainer.CameraRotation.Zero;
            float lean = GeneralSettings.AllowLeanCameraTilt.Value ? zero.z : 0f;
            __instance.HandsContainer.CameraRotation.Zero = new Vector3(zero.x, zero.y, lean);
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
            Vector2 scale = Vector2.one * 0.01f;

            Player player = Util.GetLocalPlayer();
            if (player == null) return;

            CameraOffsetComponent cameraShake = player.gameObject.GetComponent<CameraOffsetComponent>();
            if (cameraShake == null)
            {
                return;
            }

            Vector3 slowShake = cameraShake.SlowShakeSpring.Position;
            Vector3 fastShake = cameraShake.FastShakeSpring.Position;
            Vector3 cameraRecoil = cameraShake.CameraSpring.Position;

            Vector3 cameraPosOffset = slowShake + fastShake;
            Vector3 cameraAngOffset = cameraRecoil;

            cameraPosOffset *= scale;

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

                DebugLogger.LogInfo($"vertical mult: {verticalMult}, horizontal mult: {horizontalMult}");

                float recoilVertical = weaponRecoil.y * scaleVert * stanceMult * mountedMult * aimingMult * verticalMult * globalVerticalMult;
                float recoilHorizontal = weaponRecoil.x * scaleHor * stanceMult * mountedMult * aimingMult * horizontalMult * globalHorizontalMult;

                realRecoilDirection = realRecoil.ApplyRecoil(recoilVertical, recoilHorizontal);
            }

            if (AdditionalCameraRecoilSettings.EnableAdditionalCameraRecoil.Value == true)
            {
                bool isUsingIrons = WeaponHelper.IsUsingIrons(__instance);
                float intensity = isUsingIrons ? AdditionalCameraRecoilSettings.AdditionalRecoilIronsMult.Value : AdditionalCameraRecoilSettings.AdditionalRecoilOpticsMult.Value;

                DebugLogger.LogInfo($"isUsingIrons: {isUsingIrons}");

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
