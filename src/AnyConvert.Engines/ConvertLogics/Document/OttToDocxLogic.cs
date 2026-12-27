using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OTT → DOCX.</summary>
public sealed class OttToDocxLogic : ConversionPairLogicBase
{
    public override string From => "ott";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OTT to DOCX";
}
