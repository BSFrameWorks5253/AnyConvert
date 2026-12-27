using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → TIFF.</summary>
public sealed class PcxToTiffLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to TIFF";
}
