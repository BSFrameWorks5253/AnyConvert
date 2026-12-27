using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for FB2 → TCR.</summary>
public sealed class Fb2ToTcrLogic : ConversionPairLogicBase
{
    public override string From => "fb2";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "FB2 to TCR";
}
