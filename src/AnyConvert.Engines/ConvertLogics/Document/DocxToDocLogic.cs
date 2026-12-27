using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCX → DOC.</summary>
public sealed class DocxToDocLogic : ConversionPairLogicBase
{
    public override string From => "docx";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCX to DOC";
}
