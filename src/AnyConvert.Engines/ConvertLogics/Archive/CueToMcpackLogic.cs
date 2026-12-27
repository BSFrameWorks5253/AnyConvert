using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CUE (BIN/CUE disc image) → Minecraft pack.</summary>
public sealed class CueToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "cue";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CUE (BIN/CUE disc image) to Minecraft pack";
}
