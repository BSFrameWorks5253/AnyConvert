using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → APNG.</summary>
public sealed class TiffToApngLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to APNG";
}
