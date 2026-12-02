using System;
using System.Collections.Generic;
using loaforcsSoundAPI.Core.Data;
using loaforcsSoundAPI.SoundPacks.Data.Conditions;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Moon;

[SoundAPICondition("LethalCompany:weather:name")] 
public class WeatherNameCondition : Condition
{
    public string Value { get; internal set; }

    // v81 fork: parse Value once and compare enums, so no string is built on every sound play.
    // Weathers added by mods (outside the enum) still compare by name.
    string _parsedFrom;
    LevelWeatherType? _parsed;

    public override bool Evaluate(IContext context)
    {
        if (!StartOfRound.Instance) return false;
        if (!StartOfRound.Instance.currentLevel) return false;
        LevelWeatherType weather = StartOfRound.Instance.currentLevel.currentWeather;
        if (!ReferenceEquals(_parsedFrom, Value)) {
            _parsedFrom = Value;
            _parsed = Enum.TryParse(Value, true, out LevelWeatherType w) && Enum.IsDefined(typeof(LevelWeatherType), w) ? w : null;
        }
        if (_parsed.HasValue && Enum.IsDefined(typeof(LevelWeatherType), weather)) return weather == _parsed.Value;
        return string.Equals(Value, weather.ToString(), StringComparison.OrdinalIgnoreCase);
    }
}