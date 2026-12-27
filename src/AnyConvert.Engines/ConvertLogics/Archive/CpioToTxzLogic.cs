using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → TAR.XZ.</summary>
public sealed class CpioToTxzLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to TAR.XZ";
}
