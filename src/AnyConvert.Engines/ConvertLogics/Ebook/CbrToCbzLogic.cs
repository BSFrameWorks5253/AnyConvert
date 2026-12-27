using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → CBZ.</summary>
public sealed class CbrToCbzLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to CBZ";
}
