using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → JPEG XL.</summary>
public sealed class SgiToJxlLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to JPEG XL";
}
