using System;
using UnityEngine;

namespace SPTRecoilRework.Helpers
{
    // Uses plain field math: on IL2CPP every Unity vector operator and Mathf call is a native call.
    // Once the spring has settled it stops calculating until the next impulse.
    public class RecoilSpring
    {
        private const float RestThreshold = 0.0001f;

        public bool Enabled = true;

        public float Damping = 0.8f;
        public float Stiffness = 0.2f;
        public float Speed = 1.0f;

        public Vector3 Position;
        public Vector3 Velocity;

        public bool IsAtRest { get; private set; } = true;

        // the spring always returns to zero
        public void Update(float deltaTime)
        {
            if (!Enabled || IsAtRest) return;

            float dtScaled = 1f - MathF.Exp(-deltaTime * Speed);
            float damping = MathF.Pow(Damping, dtScaled);

            Step(ref Position.x, ref Velocity.x, dtScaled, damping);
            Step(ref Position.y, ref Velocity.y, dtScaled, damping);
            Step(ref Position.z, ref Velocity.z, dtScaled, damping);

            if (IsSmall(Position) && IsSmall(Velocity))
            {
                Position = default;
                Velocity = default;
                IsAtRest = true;
            }
        }

        public void ApplyImpulse(Vector3 dir)
        {
            Velocity.x += dir.x;
            Velocity.y += dir.y;
            Velocity.z += dir.z;
            IsAtRest = false;
        }

        private void Step(ref float position, ref float velocity, float dtScaled, float damping)
        {
            velocity += -position * Stiffness * dtScaled;
            velocity *= damping;
            position += velocity * dtScaled;
        }

        private static bool IsSmall(Vector3 v) =>
            MathF.Abs(v.x) < RestThreshold && MathF.Abs(v.y) < RestThreshold && MathF.Abs(v.z) < RestThreshold;
    }
}
