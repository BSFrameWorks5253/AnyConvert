using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCX → DOTX.</summary>
public sealed class DocxToDotxLogic : ConversionPairLogicBase
{
    public override string From => "docx";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCX to DOTX";
}
