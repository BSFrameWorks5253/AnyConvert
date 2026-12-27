using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → TCR.</summary>
public sealed class CbtToTcrLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to TCR";
}
