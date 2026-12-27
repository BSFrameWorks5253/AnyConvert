using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → KEPUB.</summary>
public sealed class AzwToKepubLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to KEPUB";
}
