using EFT;
using EFT.Animations;
using System;

namespace SPTRecoilRework.Helpers
{
    // Every change the mod makes is gated on one of these, so bots keep the game's own behaviour.
    // When ownership can't be established the answer is "not ours".
    public static class OwnPlayer
    {
        // true while the game is calculating the local player's recoil
        public static bool IsCalculatingRecoil { get; internal set; }

        // the local player's hand rotation recoil, noted when they equip a weapon
        public static IntPtr HandRotationRecoil { get; internal set; }

        public static bool Is(Player player) => player != null && player.IsYourPlayer;

        public static bool Owns(ProceduralWeaponAnimation pwa)
        {
            Player player = Util.GetLocalPlayer();
            if (player == null) return false;

            ProceduralWeaponAnimation local = player.ProceduralWeaponAnimation;
            return local != null && local.Pointer == pwa.Pointer;
        }
    }
}
