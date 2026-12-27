using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CUE (BIN/CUE disc image) → 7Z.</summary>
public sealed class CueToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "cue";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CUE (BIN/CUE disc image) to 7Z";
}
