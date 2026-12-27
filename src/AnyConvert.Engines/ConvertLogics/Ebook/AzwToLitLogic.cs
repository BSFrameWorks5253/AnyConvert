using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → LIT.</summary>
public sealed class AzwToLitLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to LIT";
}
