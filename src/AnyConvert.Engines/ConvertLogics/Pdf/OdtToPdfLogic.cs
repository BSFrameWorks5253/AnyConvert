using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for ODT → PDF.</summary>
public sealed class OdtToPdfLogic : ConversionPairLogicBase
{
    public override string From => "odt";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "ODT to PDF";
}
