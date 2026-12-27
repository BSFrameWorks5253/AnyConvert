using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for RTF → DOCX.</summary>
public sealed class RtfToDocxLogic : ConversionPairLogicBase
{
    public override string From => "rtf";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "RTF to DOCX";
}
