using System;
using loaforcsSoundAPI.SoundPacks.Data.Conditions;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Dungeon;

[SoundAPICondition("LethalCompany:dungeon:name")]
public class DungeonNameCondition : Condition {
	public string Value { get; internal set; }
	
	public override bool Evaluate(IContext context) {
		if (!RoundManager.Instance) return false;
		if (!RoundManager.Instance.dungeonGenerator) return false;
		var flow = RoundManager.Instance.dungeonGenerator.Generator?.DungeonFlow;   // v81 fork: Generator can be null between rounds
		if (!flow) return false;
		string dungeonName = flow.name;
		return string.Equals(Value, dungeonName, StringComparison.OrdinalIgnoreCase);
	}
	
	// todo: validate
}