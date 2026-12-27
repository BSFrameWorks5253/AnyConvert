using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → QOI.</summary>
public sealed class PpmToQoiLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to QOI";
}
