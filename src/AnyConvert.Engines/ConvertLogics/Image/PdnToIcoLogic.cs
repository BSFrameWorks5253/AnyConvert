using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → ICO.</summary>
public sealed class PdnToIcoLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to ICO";
}
