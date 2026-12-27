using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → XPM.</summary>
public sealed class HdrToXpmLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to XPM";
}
