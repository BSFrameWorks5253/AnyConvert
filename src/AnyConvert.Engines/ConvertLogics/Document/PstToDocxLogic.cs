using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PST → DOCX.</summary>
public sealed class PstToDocxLogic : ConversionPairLogicBase
{
    public override string From => "pst";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PST to DOCX";
}
