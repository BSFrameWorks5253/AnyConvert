using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ODT → DOCX.</summary>
public sealed class OdtToDocxLogic : ConversionPairLogicBase
{
    public override string From => "odt";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ODT to DOCX";
}
