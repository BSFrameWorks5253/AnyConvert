using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ABW → DOCX.</summary>
public sealed class AbwToDocxLogic : ConversionPairLogicBase
{
    public override string From => "abw";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ABW to DOCX";
}
