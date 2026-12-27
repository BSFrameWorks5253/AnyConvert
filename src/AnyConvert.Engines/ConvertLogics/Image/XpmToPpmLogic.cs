using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → PPM.</summary>
public sealed class XpmToPpmLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to PPM";
}
