using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ClarisWorks → DOCX.</summary>
public sealed class CwkToDocxLogic : ConversionPairLogicBase
{
    public override string From => "cwk";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ClarisWorks to DOCX";
}
