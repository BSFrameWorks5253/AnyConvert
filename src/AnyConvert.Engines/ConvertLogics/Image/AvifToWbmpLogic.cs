using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → WBMP.</summary>
public sealed class AvifToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to WBMP";
}
