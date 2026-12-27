using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → GZ.</summary>
public sealed class CpioToGzLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to GZ";
}
