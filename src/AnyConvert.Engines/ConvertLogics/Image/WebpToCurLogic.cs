using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → CUR.</summary>
public sealed class WebpToCurLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to CUR";
}
