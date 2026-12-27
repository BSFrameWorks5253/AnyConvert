using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOT → DOCX.</summary>
public sealed class DotToDocxLogic : ConversionPairLogicBase
{
    public override string From => "dot";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOT to DOCX";
}
