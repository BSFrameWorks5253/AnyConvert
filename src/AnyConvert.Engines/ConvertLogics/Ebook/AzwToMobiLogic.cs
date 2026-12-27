using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → MOBI.</summary>
public sealed class AzwToMobiLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to MOBI";
}
