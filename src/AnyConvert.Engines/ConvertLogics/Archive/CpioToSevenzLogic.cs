using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → 7Z.</summary>
public sealed class CpioToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to 7Z";
}
