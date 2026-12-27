using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCX → OTT.</summary>
public sealed class DocxToOttLogic : ConversionPairLogicBase
{
    public override string From => "docx";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCX to OTT";
}
