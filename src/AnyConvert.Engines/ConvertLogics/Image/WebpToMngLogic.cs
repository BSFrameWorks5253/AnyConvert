using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → MNG.</summary>
public sealed class WebpToMngLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to MNG";
}
