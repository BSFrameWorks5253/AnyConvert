using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for T602 → DOCX.</summary>
public sealed class Six02ToDocxLogic : ConversionPairLogicBase
{
    public override string From => "602";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "T602 to DOCX";
}
