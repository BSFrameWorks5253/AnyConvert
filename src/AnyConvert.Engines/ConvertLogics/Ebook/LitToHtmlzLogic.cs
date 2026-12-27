using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → HTMLZ.</summary>
public sealed class LitToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to HTMLZ";
}
