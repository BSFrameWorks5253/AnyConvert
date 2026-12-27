using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for SDW → DOCX.</summary>
public sealed class SdwToDocxLogic : ConversionPairLogicBase
{
    public override string From => "sdw";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "SDW to DOCX";
}
