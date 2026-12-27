using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CUE (BIN/CUE disc image) → TAR.XZ.</summary>
public sealed class CueToTxzLogic : ConversionPairLogicBase
{
    public override string From => "cue";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CUE (BIN/CUE disc image) to TAR.XZ";
}
