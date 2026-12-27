using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → TCR.</summary>
public sealed class CbzToTcrLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to TCR";
}
