using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CUE (BIN/CUE disc image) → TAR.BZ2.</summary>
public sealed class CueToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "cue";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CUE (BIN/CUE disc image) to TAR.BZ2";
}
