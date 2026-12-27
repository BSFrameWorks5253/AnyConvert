using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → PCX.</summary>
public sealed class WebpToPcxLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to PCX";
}
