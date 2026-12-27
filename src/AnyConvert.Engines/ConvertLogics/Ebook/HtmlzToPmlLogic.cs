using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → PML.</summary>
public sealed class HtmlzToPmlLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to PML";
}
