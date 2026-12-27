using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → APNG.</summary>
public sealed class PdnToApngLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to APNG";
}
