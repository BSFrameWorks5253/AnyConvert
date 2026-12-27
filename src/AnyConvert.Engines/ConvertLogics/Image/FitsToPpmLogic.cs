using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → PPM.</summary>
public sealed class FitsToPpmLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to PPM";
}
