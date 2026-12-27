using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → WEBP.</summary>
public sealed class PdnToWebpLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to WEBP";
}
