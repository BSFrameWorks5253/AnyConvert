using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pages → DOCX.</summary>
public sealed class PagesToDocxLogic : ConversionPairLogicBase
{
    public override string From => "pages";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pages to DOCX";
}
