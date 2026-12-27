using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → XPM.</summary>
public sealed class PpmToXpmLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to XPM";
}
