using BepInEx;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using SPTRecoilRework.Components;
using SPTRecoilRework.Config;
using SPTRecoilRework.Config.Settings;
using SPTRecoilRework.Helpers;
using SPTRecoilRework.Patches;
using SPTushonka.Reflection.Patching;
using System;

namespace SPTRecoilRework
{
    [BepInPlugin("com.pein.camerarecoilmod", "SPTRecoilReworkLegacy", "2.4.0")]
    [BepInDependency("com.sptushonka.core")]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            DebugLogger.Logger = Log;

            UnityConfigConverters.Register();

            DebugSettings.Bind(Config, 0, Category.Debug);
            GeneralSettings.Bind(Config, 1, Category.General);
            // WeaponSwaySettings.Bind(Config, 3, Category.WeaponSway);
            RealRecoilSettings.Bind(Config, 2, Category.ReallyReal);
            CameraRecoilSettings.Bind(Config, 3, Category.CameraRecoil);
            AdditionalCameraRecoilSettings.Bind(Config, 4, Category.AdditionalCamera);
            RecoilSettings.Bind(Config, 5, Category.RecoilSettings);
            PistolRecoilSettings.Bind(Config, 6, Category.PistolRecoilSettings);

            ClassInjector.RegisterTypeInIl2Cpp<RealRecoilComponent>();
            ClassInjector.RegisterTypeInIl2Cpp<CameraOffsetComponent>();

            TryEnable(new RecoilProcessPatch());
            TryEnable(new CameraRecoilRotationPatch());
            TryEnable(new CameraLeanPatch());
            TryEnable(new ShootPatch());
            TryEnable(new DisableStableRecoilPatch());
            TryEnable(new DisableStableRecoilOnShotPatch());
            TryEnable(new LerpCameraPatch());
            TryEnable(new RecalculateRecoilOnWeaponSwitchPatch());
            TryEnable(new SetPlayerAimingPatch());
            TryEnable(new FixedUpdateScopePatch());
            TryEnable(new AddRecoilForceScopePatch());
            TryEnable(new RollCalculatePatch());
            TryEnable(new RollOnShootPatch());
            TryEnable(new ShiftWeaponRootPatch());
            TryEnable(new UpdateHipAccuracyPatch());

            Config.SettingChanged += (_, _) => ApplyChangedSettings();
        }

        private void ApplyChangedSettings()
        {
            try
            {
                RecalculateRecoilOnWeaponSwitchPatch.Reapply();
            }
            catch (Exception e)
            {
                Log.LogWarning($"Could not apply the new setting yet, it will apply on weapon switch: {e.Message}");
            }
        }

        // one failing patch should not stop the others from loading
        private void TryEnable(ModulePatch patch)
        {
            try
            {
                patch.Enable();
            }
            catch (Exception e)
            {
                Log.LogError($"{patch.GetType().Name} failed: {e}");
            }
        }
    }
}
