using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → JPEG XL.</summary>
public sealed class AsepriteToJxlLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to JPEG XL";
}
