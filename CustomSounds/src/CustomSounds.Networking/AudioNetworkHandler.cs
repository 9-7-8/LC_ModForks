using Unity.Netcode;

namespace CustomSounds.Networking;

// The network object CustomSounds spawns. Since 2.3.0 it has no network calls (syncing was removed upstream); it's kept so
// lobbies match players running the original 2.3.x. NetcodePatcher generates the Netcode overrides at build.
public class AudioNetworkHandler : NetworkBehaviour
{
    public static AudioNetworkHandler Instance { get; private set; }

    // v81 fork: Instance was never set in 2.3.2.
    public override void OnNetworkSpawn()
    {
        Instance = this;
        base.OnNetworkSpawn();
    }

    public override void OnNetworkDespawn()
    {
        if (Instance == this)
            Instance = null;
        base.OnNetworkDespawn();
    }
}
