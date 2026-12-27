using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → SGI.</summary>
public sealed class PpmToSgiLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to SGI";
}
