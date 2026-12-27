using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → CBZ.</summary>
public sealed class TcrToCbzLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to CBZ";
}
