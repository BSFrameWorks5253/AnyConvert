using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for APNG → PDF.</summary>
public sealed class ApngToPdfLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "APNG to PDF";
}
