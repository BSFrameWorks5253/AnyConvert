using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → XPM.</summary>
public sealed class JxlToXpmLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to XPM";
}
