using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTX → DOCX.</summary>
public sealed class DotxToDocxLogic : ConversionPairLogicBase
{
    public override string From => "dotx";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTX to DOCX";
}
