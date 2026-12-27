using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → PCX.</summary>
public sealed class TiffToPcxLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to PCX";
}
