using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → PNG.</summary>
public sealed class PpmToPngLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to PNG";
}
