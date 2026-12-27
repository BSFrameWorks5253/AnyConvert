using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → DPX.</summary>
public sealed class WebpToDpxLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to DPX";
}
