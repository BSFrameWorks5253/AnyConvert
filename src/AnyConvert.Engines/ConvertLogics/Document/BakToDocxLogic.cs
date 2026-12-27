using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for BAK → DOCX.</summary>
public sealed class BakToDocxLogic : ConversionPairLogicBase
{
    public override string From => "bak";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "BAK to DOCX";
}
