using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CUE (BIN/CUE disc image) → TAR.GZ.</summary>
public sealed class CueToTgzLogic : ConversionPairLogicBase
{
    public override string From => "cue";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CUE (BIN/CUE disc image) to TAR.GZ";
}
