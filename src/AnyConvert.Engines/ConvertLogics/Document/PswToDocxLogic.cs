using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pocket Word → DOCX.</summary>
public sealed class PswToDocxLogic : ConversionPairLogicBase
{
    public override string From => "psw";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pocket Word to DOCX";
}
