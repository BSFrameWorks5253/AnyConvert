using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CUE (BIN/CUE disc image) → Minecraft add-on.</summary>
public sealed class CueToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "cue";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CUE (BIN/CUE disc image) to Minecraft add-on";
}
