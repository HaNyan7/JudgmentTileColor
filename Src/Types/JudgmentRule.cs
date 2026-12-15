using System.Runtime.CompilerServices;

namespace JudgmentTileColor.Src.Types;

public enum HitMarginOption
{
    TooEarly,
    VeryEarly,
    EarlyPerfect,

    PerfectMinus,
    XPerfect,
    PerfectPlus,

    LatePerfect,
    VeryLate,
    TooLate,

    Custom,
}

public static class HitMarginOptionExtensions
{
    public static string ToLabel(this HitMarginOption option)
    {
        return option switch
        {
            HitMarginOption.TooEarly => "Early!!",
            HitMarginOption.VeryEarly => "Early!",
            HitMarginOption.EarlyPerfect => "Early",

            HitMarginOption.PerfectMinus => "EPerfect",
            HitMarginOption.XPerfect => "XPerfect",
            HitMarginOption.PerfectPlus => "LPerfect",

            HitMarginOption.LatePerfect => "Late",
            HitMarginOption.VeryLate => "Late!",
            HitMarginOption.TooLate => "Late!!",

            HitMarginOption.Custom => "Custom",
            _ => null
        };
    }
}

public sealed class JudgmentRule
{
    public HitMarginOption Option;
    public string Hex;

    public float MinOffsetMs;
    public float MaxOffsetMs;

    public JudgmentRule() : this(HitMarginOption.Custom, "#FFFFFF", 0f, 0f)
    {
    }

    public JudgmentRule(HitMarginOption option, string hex, float minOffsetMs, float maxOffsetMs)
    {
        Option = option;
        Hex = hex;
        MinOffsetMs = minOffsetMs;
        MaxOffsetMs = maxOffsetMs;
    }
}
