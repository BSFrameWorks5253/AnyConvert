using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → MNG.</summary>
public sealed class PdnToMngLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to MNG";
}
