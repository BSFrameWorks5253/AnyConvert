using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → XZ.</summary>
public sealed class CpioToXzLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to XZ";
}
