using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → TAR.XZ.</summary>
public sealed class GzToTxzLogic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to TAR.XZ";
}
