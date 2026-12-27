using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → Garry's Mod addon (GMA).</summary>
public sealed class CpioToGmaLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to Garry's Mod addon (GMA)";
}
