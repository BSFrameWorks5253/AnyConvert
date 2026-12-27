using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCX → FODT.</summary>
public sealed class DocxToFodtLogic : ConversionPairLogicBase
{
    public override string From => "docx";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCX to FODT";
}
