using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for OTT → PDF.</summary>
public sealed class OttToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ott";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "OTT to PDF";
}
