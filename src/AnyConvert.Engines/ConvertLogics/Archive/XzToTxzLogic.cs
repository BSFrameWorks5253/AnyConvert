using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → TAR.XZ.</summary>
public sealed class XzToTxzLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to TAR.XZ";
}
