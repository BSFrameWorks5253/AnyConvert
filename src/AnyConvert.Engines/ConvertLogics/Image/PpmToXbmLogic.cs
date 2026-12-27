using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → XBM.</summary>
public sealed class PpmToXbmLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to XBM";
}
