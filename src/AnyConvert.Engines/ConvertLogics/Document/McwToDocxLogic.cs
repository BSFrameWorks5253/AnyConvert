using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MacWrite → DOCX.</summary>
public sealed class McwToDocxLogic : ConversionPairLogicBase
{
    public override string From => "mcw";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MacWrite to DOCX";
}
