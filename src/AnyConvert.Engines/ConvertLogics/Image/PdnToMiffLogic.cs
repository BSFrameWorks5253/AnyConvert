using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → MIFF.</summary>
public sealed class PdnToMiffLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to MIFF";
}
