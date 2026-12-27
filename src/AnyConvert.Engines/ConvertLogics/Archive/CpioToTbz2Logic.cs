using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → TAR.BZ2.</summary>
public sealed class CpioToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to TAR.BZ2";
}
