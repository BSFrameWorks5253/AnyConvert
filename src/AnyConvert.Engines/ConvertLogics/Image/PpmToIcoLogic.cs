using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → ICO.</summary>
public sealed class PpmToIcoLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to ICO";
}
