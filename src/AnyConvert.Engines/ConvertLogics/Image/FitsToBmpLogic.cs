using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → BMP.</summary>
public sealed class FitsToBmpLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to BMP";
}
