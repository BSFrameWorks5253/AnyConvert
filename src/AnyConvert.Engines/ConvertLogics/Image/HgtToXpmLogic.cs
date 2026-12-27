using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → XPM.</summary>
public sealed class HgtToXpmLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to XPM";
}
