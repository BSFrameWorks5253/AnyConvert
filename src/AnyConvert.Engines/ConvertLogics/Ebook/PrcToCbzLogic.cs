using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → CBZ.</summary>
public sealed class PrcToCbzLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to CBZ";
}
