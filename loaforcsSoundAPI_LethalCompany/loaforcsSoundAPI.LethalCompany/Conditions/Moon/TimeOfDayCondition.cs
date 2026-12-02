using System;
using GameNetcodeStuff;
using loaforcsSoundAPI.LethalCompany.Conditions.Contexts;
using loaforcsSoundAPI.SoundPacks.Data.Conditions;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Moon;

[SoundAPICondition("LethalCompany:moon:time_of_day")]
public class TimeOfDayCondition : Condition {
	public string Value { get; internal set; }

	// v81 fork: parse Value once and compare enums instead of building a string on every sound play.
	string _parsedFrom;
	DayMode? _parsed;

	public override bool Evaluate(IContext context) {
		if (!TimeOfDay.Instance) return false;
		if (!ReferenceEquals(_parsedFrom, Value)) {
			_parsedFrom = Value;
			_parsed = Enum.TryParse(Value, true, out DayMode m) ? m : null;
		}
		return _parsed.HasValue && TimeOfDay.Instance.dayMode == _parsed.Value;
	}
	
	// todo: validate
}