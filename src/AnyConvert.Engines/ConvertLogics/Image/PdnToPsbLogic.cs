using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → PSB.</summary>
public sealed class PdnToPsbLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to PSB";
}
