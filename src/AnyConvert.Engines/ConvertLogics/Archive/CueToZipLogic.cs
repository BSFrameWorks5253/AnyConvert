using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CUE (BIN/CUE disc image) → ZIP.</summary>
public sealed class CueToZipLogic : ConversionPairLogicBase
{
    public override string From => "cue";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CUE (BIN/CUE disc image) to ZIP";
}
