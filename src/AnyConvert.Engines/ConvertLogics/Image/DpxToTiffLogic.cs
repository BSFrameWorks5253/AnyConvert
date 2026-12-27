using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → TIFF.</summary>
public sealed class DpxToTiffLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to TIFF";
}
