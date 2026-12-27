using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → DDS.</summary>
public sealed class RasToDdsLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to DDS";
}
