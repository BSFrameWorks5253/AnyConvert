using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → CBR.</summary>
public sealed class CbzToCbrLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to CBR";
}
