using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CUE (BIN/CUE disc image) → Garry's Mod addon (GMA).</summary>
public sealed class CueToGmaLogic : ConversionPairLogicBase
{
    public override string From => "cue";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CUE (BIN/CUE disc image) to Garry's Mod addon (GMA)";
}
