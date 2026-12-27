using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOC → DOCX.</summary>
public sealed class DocToDocxLogic : ConversionPairLogicBase
{
    public override string From => "doc";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOC to DOCX";
}
