using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → SGI.</summary>
public sealed class PdnToSgiLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to SGI";
}
