using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → XPM.</summary>
public sealed class TiffToXpmLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to XPM";
}
