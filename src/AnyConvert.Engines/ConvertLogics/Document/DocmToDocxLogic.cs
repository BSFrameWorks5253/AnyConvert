using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCM → DOCX.</summary>
public sealed class DocmToDocxLogic : ConversionPairLogicBase
{
    public override string From => "docm";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCM to DOCX";
}
