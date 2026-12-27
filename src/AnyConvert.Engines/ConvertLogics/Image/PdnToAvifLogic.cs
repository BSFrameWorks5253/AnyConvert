using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → AVIF.</summary>
public sealed class PdnToAvifLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to AVIF";
}
