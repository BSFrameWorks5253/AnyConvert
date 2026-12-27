using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for FODT → DOCX.</summary>
public sealed class FodtToDocxLogic : ConversionPairLogicBase
{
    public override string From => "fodt";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "FODT to DOCX";
}
