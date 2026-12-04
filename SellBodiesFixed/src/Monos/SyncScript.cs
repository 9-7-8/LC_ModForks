using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace SellBodies.Monos
{
    public abstract class SyncScript : NetworkBehaviour
    {
        public GrabbableObject prop;
        public bool justSpawned = true;
        public Quaternion spawnRotation;

        // v81 fork: the items whose sync script still waits for them to land (justSpawned). The original looked up
        // SyncScript with GetComponent in every GrabbableObject's LateUpdate, every frame; the patch now only looks here.
        internal static readonly Dictionary<GrabbableObject, SyncScript> WaitingToLand = new Dictionary<GrabbableObject, SyncScript>();

        protected virtual void Awake()
        {
            GrabbableObject item = GetComponent<GrabbableObject>();
            if (item != null && justSpawned)
            {
                WaitingToLand[item] = this;
            }
        }

        public override void OnDestroy()
        {
            GrabbableObject item = GetComponent<GrabbableObject>();
            if (item != null && WaitingToLand.TryGetValue(item, out SyncScript waiting) && waiting == this)
            {
                WaitingToLand.Remove(item);
            }
            base.OnDestroy();
        }
    }
}
