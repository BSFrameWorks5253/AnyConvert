using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → TAR.XZ.</summary>
public sealed class TlzToTxzLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to TAR.XZ";
}
