using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → CBZ.</summary>
public sealed class KepubToCbzLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to CBZ";
}
