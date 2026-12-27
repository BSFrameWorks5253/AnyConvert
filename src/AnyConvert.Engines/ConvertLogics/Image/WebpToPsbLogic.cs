using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → PSB.</summary>
public sealed class WebpToPsbLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to PSB";
}
