using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → JPEG XL.</summary>
public sealed class XpmToJxlLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to JPEG XL";
}
