using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → JPEG XL.</summary>
public sealed class IcnsToJxlLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to JPEG XL";
}
