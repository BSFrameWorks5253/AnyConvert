using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → SNB.</summary>
public sealed class LrfToSnbLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to SNB";
}
