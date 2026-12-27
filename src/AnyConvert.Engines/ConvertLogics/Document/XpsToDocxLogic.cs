using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for XPS → DOCX.</summary>
public sealed class XpsToDocxLogic : ConversionPairLogicBase
{
    public override string From => "xps";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "XPS to DOCX";
}
