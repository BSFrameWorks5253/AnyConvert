using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → WEBP.</summary>
public sealed class TiffToWebpLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to WEBP";
}
