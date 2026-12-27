using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → TIFF.</summary>
public sealed class ApngToTiffLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to TIFF";
}
