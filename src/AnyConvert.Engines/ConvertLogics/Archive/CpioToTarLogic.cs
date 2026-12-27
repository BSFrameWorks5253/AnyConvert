using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → TAR.</summary>
public sealed class CpioToTarLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to TAR";
}
