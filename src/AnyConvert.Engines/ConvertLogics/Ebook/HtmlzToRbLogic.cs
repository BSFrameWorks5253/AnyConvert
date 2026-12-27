using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → RB.</summary>
public sealed class HtmlzToRbLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to RB";
}
