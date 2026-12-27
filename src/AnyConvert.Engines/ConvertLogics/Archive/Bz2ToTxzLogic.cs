using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for BZ2 → TAR.XZ.</summary>
public sealed class Bz2ToTxzLogic : ConversionPairLogicBase
{
    public override string From => "bz2";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "BZ2 to TAR.XZ";
}
