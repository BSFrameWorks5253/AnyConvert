using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → CBZ.</summary>
public sealed class AzwToCbzLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to CBZ";
}
