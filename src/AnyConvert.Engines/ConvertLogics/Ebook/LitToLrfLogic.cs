using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → LRF.</summary>
public sealed class LitToLrfLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to LRF";
}
