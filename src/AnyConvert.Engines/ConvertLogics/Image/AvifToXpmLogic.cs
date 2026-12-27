using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → XPM.</summary>
public sealed class AvifToXpmLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to XPM";
}
