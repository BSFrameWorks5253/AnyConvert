using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → TAR.XZ.</summary>
public sealed class SplitToTxzLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to TAR.XZ";
}
