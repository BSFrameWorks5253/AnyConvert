using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → TCR.</summary>
public sealed class CbcToTcrLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to TCR";
}
