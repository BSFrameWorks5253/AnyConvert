using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → CUR.</summary>
public sealed class PpmToCurLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to CUR";
}
