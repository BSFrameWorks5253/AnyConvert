using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → MIFF.</summary>
public sealed class TiffToMiffLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to MIFF";
}
