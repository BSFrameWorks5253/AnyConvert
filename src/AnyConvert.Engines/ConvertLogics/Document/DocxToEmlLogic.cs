using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCX → EML.</summary>
public sealed class DocxToEmlLogic : ConversionPairLogicBase
{
    public override string From => "docx";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCX to EML";
}
