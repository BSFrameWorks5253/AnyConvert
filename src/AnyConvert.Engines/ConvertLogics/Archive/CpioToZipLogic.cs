using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → ZIP.</summary>
public sealed class CpioToZipLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to ZIP";
}
