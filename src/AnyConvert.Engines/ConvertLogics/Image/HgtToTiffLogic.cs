using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → TIFF.</summary>
public sealed class HgtToTiffLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to TIFF";
}
