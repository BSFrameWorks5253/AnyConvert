using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OpenXPS → DOCX.</summary>
public sealed class OxpsToDocxLogic : ConversionPairLogicBase
{
    public override string From => "oxps";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OpenXPS to DOCX";
}
