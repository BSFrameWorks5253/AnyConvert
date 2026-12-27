using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCX → RTF.</summary>
public sealed class DocxToRtfLogic : ConversionPairLogicBase
{
    public override string From => "docx";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCX to RTF";
}
