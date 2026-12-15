using JudgmentTileColor.Src.Types;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityModManagerNet;

namespace JudgmentTileColor.Settings;

[XmlType("JudgmentTileColorSettings")]
[XmlRoot("ModSettings")]
public sealed class ModSettings : UnityModManager.ModSettings
{
    [XmlIgnore]
    public List<JudgmentRule> JudgmentRules = new()
    {
        new(HitMarginOption.TooEarly, "#2979FF", 0f, 0f),
        new(HitMarginOption.VeryEarly, "#64B5F6", 0f, 0f),
        new(HitMarginOption.EarlyPerfect, "#BBDEFB", 0f, 0f),
        new(HitMarginOption.LatePerfect, "#FFCDD2", 0f, 0f),
        new(HitMarginOption.VeryLate, "#EF5350", 0f, 0f),
        new(HitMarginOption.TooLate, "#FF1744", 0f, 0f),
    };

    // Replace the defaults when a saved list exists, including an empty list.
    [XmlArray("JudgmentRules")]
    public JudgmentRule[] SavedJudgmentRules
    {
        get => JudgmentRules.ToArray();
        set => JudgmentRules = value == null ? new() : new(value);
    }

    public override void Save(UnityModManager.ModEntry modEntry)
    {
        Save(this, modEntry);
    }
}
