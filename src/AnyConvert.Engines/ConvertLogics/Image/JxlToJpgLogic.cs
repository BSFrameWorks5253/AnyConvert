using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → JPG.</summary>
public sealed class JxlToJpgLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to JPG";
}
