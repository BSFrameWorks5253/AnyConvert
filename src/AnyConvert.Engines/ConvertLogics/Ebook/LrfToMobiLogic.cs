using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → MOBI.</summary>
public sealed class LrfToMobiLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to MOBI";
}
