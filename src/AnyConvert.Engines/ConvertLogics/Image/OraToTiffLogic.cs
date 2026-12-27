using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → TIFF.</summary>
public sealed class OraToTiffLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to TIFF";
}
