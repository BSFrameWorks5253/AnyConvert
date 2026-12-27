using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → JPEG XL.</summary>
public sealed class ApngToJxlLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to JPEG XL";
}
