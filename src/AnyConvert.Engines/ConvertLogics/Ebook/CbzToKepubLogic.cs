using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → KEPUB.</summary>
public sealed class CbzToKepubLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to KEPUB";
}
