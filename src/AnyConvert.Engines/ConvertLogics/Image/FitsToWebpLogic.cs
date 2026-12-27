using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → WEBP.</summary>
public sealed class FitsToWebpLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to WEBP";
}
