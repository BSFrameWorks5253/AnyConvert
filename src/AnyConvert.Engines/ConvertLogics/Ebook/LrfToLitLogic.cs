using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → LIT.</summary>
public sealed class LrfToLitLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to LIT";
}
