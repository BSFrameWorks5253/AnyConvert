using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → CBZ.</summary>
public sealed class HtmlzToCbzLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to CBZ";
}
