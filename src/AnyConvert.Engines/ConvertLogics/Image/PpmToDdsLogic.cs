using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → DDS.</summary>
public sealed class PpmToDdsLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to DDS";
}
