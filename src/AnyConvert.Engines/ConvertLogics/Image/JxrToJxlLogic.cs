using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → JPEG XL.</summary>
public sealed class JxrToJxlLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to JPEG XL";
}
