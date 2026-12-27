using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → SNB.</summary>
public sealed class HtmlzToSnbLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to SNB";
}
