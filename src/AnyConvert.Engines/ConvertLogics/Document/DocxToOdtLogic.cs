using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCX → ODT.</summary>
public sealed class DocxToOdtLogic : ConversionPairLogicBase
{
    public override string From => "docx";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCX to ODT";
}
