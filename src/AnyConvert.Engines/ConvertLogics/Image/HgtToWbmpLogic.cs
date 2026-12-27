using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → WBMP.</summary>
public sealed class HgtToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to WBMP";
}
