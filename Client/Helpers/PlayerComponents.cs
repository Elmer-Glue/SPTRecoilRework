using EFT;
using UnityEngine;

namespace SPTRecoilRework.Helpers
{
    // Adds the mod's components when first needed, so nothing depends on patching Player.Init.
    public static class PlayerComponents
    {
        public static T GetOrAdd<T>(Player player) where T : MonoBehaviour
        {
            T component = player.gameObject.GetComponent<T>();
            return component != null ? component : player.gameObject.AddComponent<T>();
        }
    }
}
