using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OFD → DOCX.</summary>
public sealed class OfdToDocxLogic : ConversionPairLogicBase
{
    public override string From => "ofd";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OFD to DOCX";
}
