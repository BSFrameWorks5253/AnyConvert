using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → TAR.XZ.</summary>
public sealed class IsoToTxzLogic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to TAR.XZ";
}
