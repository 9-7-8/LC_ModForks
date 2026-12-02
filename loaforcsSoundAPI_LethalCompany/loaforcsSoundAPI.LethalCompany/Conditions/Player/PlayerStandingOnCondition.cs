using System;
using loaforcsSoundAPI.LethalCompany.Conditions.Contexts;
using loaforcsSoundAPI.SoundPacks.Data.Conditions;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Player;

[SoundAPICondition("LethalCompany:player:standing_on")]
public class PlayerStandingOnCondition : Condition<PlayerContext> {
	public string Value { get; internal set; }
    
	protected override bool EvaluateWithContext(PlayerContext context) {
		if (context == null || !context.Player) return false;

		// v81 fork: guard the lookup; a bad index or a missing StartOfRound used to throw on every footstep
		if (!StartOfRound.Instance) return false;
		FootstepSurface[] surfaces = StartOfRound.Instance.footstepSurfaces;
		int i = context.Player.currentFootstepSurfaceIndex;
		if (surfaces == null || i < 0 || i >= surfaces.Length || surfaces[i] == null) return false;
		return string.Equals(Value, surfaces[i].surfaceTag, StringComparison.OrdinalIgnoreCase);
	}
	
	protected override bool EvaluateFallback(IContext context) {
		if (!GameNetworkManager.Instance) return false;
		return EvaluateWithContext(new PlayerContext(GameNetworkManager.Instance.localPlayerController));
	}
	// todo: validate
}