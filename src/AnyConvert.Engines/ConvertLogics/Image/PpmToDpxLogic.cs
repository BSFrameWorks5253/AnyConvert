using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → DPX.</summary>
public sealed class PpmToDpxLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to DPX";
}
