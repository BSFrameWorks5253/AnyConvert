using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW4 → TCR.</summary>
public sealed class Azw4ToTcrLogic : ConversionPairLogicBase
{
    public override string From => "azw4";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW4 to TCR";
}
