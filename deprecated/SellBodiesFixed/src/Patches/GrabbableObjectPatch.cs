using HarmonyLib;
using SellBodies.Monos;

namespace SellBodies.Patches
{
    [HarmonyPatch(typeof(GrabbableObject))]
    internal class GrabbableObjectPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch("LateUpdate")]
        static void LateUpdatePatch(GrabbableObject __instance)
        {
            // v81 fork: a dictionary lookup (none at all when nothing is waiting) instead of GetComponent on every item
            // every frame; same result: the first frame a body, mask or shotgun has hit the ground, it gets its spawn rotation.
            if (SyncScript.WaitingToLand.Count == 0 || !SyncScript.WaitingToLand.TryGetValue(__instance, out SyncScript itemSyncScript))
            {
                return;
            }
            if (itemSyncScript.justSpawned && __instance.hasHitGround)
            {
                __instance.gameObject.transform.rotation = itemSyncScript.spawnRotation;
                itemSyncScript.justSpawned = false;
                SyncScript.WaitingToLand.Remove(__instance);
            }
        }
    }
}
