using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → JPEG XL.</summary>
public sealed class ExrToJxlLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to JPEG XL";
}
