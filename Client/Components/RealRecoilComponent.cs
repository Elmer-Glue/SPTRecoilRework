using EFT;
using Il2CppInterop.Runtime.Attributes;
using SPTRecoilRework.Config.Settings;
using SPTRecoilRework.Helpers;
using UnityEngine;

namespace SPTRecoilRework.Components
{
    public class RealRecoilComponent : MonoBehaviour
    {
        public RealRecoilComponent(System.IntPtr ptr) : base(ptr) { }

        [HideFromIl2Cpp]
        public RecoilSpring RecoilSpring { get; private set; }
        public Vector2 RecoilDirection = Vector2.zero;
        
        private Player _player;

        private void Awake()
        {
            _player = GetComponent<Player>();
            RecoilSpring = new RecoilSpring()
            {
                Damping = 0.2f,
                Stiffness = 15f,
                Speed = 30f
            };
        }

        private void FixedUpdate()
        {
            if (_player == null) return;

            if (RealRecoilSettings.EnableRealRecoilAlternateSystem.Value == true)
            {
                if (RecoilSpring.IsAtRest) return;

                float dt = Time.fixedDeltaTime;
                RecoilSpring.Update(dt);

                Vector2 dir = default;
                dir.x = RecoilSpring.Velocity.x * dt;
                dir.y = RecoilSpring.Velocity.y * dt;

                _player.Rotate(dir, true);
            }
            else
            {
                if (RecoilDirection.x == 0f && RecoilDirection.y == 0f) return;

                float keep = 1f - System.Math.Clamp(RealRecoilSettings.RealRecoilDecaySpeed.Value * Time.fixedDeltaTime, 0f, 0.9f);
                RecoilDirection.x *= keep;
                RecoilDirection.y *= keep;

                if (System.MathF.Abs(RecoilDirection.x) < 0.0001f && System.MathF.Abs(RecoilDirection.y) < 0.0001f)
                {
                    RecoilDirection = default;
                    return;
                }

                _player.Rotate(RecoilDirection, true);
            }
        }

        [HideFromIl2Cpp]
        public Vector2 ApplyRecoil(float verticalAmount, float horizontalAmount, bool randomHorizontal = true)
        {
            float vertical = verticalAmount;
            float horizontal = randomHorizontal ? Random.Range(-horizontalAmount, horizontalAmount) : horizontalAmount;

            if (RealRecoilSettings.EnableRealRecoilAlternateSystem.Value == true)
            {
                RecoilSpring.ApplyImpulse(new Vector3(horizontal, -vertical, 0) * 100);
            }
            else
            {
                RecoilDirection.x = horizontal;
                RecoilDirection.y = -vertical;
            }

            return new Vector2(horizontal, vertical);
        }
    }
}
