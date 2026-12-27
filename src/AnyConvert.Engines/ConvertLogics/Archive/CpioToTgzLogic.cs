using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → TAR.GZ.</summary>
public sealed class CpioToTgzLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to TAR.GZ";
}
