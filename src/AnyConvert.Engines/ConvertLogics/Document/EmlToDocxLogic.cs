using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for EML → DOCX.</summary>
public sealed class EmlToDocxLogic : ConversionPairLogicBase
{
    public override string From => "eml";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "EML to DOCX";
}
