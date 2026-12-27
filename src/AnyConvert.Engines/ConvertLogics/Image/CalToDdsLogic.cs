using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → DDS.</summary>
public sealed class CalToDdsLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to DDS";
}
