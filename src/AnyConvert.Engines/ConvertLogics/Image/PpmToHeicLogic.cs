using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → HEIC.</summary>
public sealed class PpmToHeicLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to HEIC";
}
