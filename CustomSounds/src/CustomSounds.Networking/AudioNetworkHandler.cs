using Unity.Netcode;

namespace CustomSounds.Networking;

// The network object CustomSounds spawns. Since 2.3.0 it has no network calls (syncing was removed upstream).
// v81 fork: the Netcode-generated overrides the decompiler copied in are left out; NetcodePatcher makes them at build.
public class AudioNetworkHandler : NetworkBehaviour
{
	public static AudioNetworkHandler Instance { get; private set; }
}
