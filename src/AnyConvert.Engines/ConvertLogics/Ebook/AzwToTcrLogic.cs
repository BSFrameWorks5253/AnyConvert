using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → TCR.</summary>
public sealed class AzwToTcrLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to TCR";
}
