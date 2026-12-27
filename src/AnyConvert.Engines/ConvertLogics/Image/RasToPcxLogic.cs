using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → PCX.</summary>
public sealed class RasToPcxLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to PCX";
}
