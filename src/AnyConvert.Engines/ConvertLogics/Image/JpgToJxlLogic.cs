using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → JPEG XL.</summary>
public sealed class JpgToJxlLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to JPEG XL";
}
