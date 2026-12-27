using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → TCR.</summary>
public sealed class MobiToTcrLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to TCR";
}
