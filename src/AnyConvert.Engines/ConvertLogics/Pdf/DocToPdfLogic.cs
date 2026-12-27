using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for DOC → PDF.</summary>
public sealed class DocToPdfLogic : ConversionPairLogicBase
{
    public override string From => "doc";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "DOC to PDF";
}
