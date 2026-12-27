using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → BZ2.</summary>
public sealed class CpioToBz2Logic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to BZ2";
}
