using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → LIT.</summary>
public sealed class HtmlzToLitLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to LIT";
}
