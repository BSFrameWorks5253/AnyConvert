using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → CBR.</summary>
public sealed class AzwToCbrLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to CBR";
}
