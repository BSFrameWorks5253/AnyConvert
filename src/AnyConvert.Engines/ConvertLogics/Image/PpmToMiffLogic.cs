using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → MIFF.</summary>
public sealed class PpmToMiffLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to MIFF";
}
