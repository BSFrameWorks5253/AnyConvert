using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → PFM.</summary>
public sealed class WebpToPfmLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to PFM";
}
