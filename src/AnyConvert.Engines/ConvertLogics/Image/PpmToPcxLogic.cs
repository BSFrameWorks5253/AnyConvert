using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → PCX.</summary>
public sealed class PpmToPcxLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to PCX";
}
