using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCX → DOCM.</summary>
public sealed class DocxToDocmLogic : ConversionPairLogicBase
{
    public override string From => "docx";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCX to DOCM";
}
