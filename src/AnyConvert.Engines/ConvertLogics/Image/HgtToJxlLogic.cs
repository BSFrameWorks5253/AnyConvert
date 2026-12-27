using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → JPEG XL.</summary>
public sealed class HgtToJxlLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to JPEG XL";
}
