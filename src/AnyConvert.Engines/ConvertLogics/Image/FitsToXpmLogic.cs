using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → XPM.</summary>
public sealed class FitsToXpmLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to XPM";
}
