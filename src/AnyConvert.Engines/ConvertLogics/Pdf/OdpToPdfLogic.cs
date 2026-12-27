using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for ODP → PDF.</summary>
public sealed class OdpToPdfLogic : ConversionPairLogicBase
{
    public override string From => "odp";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "ODP to PDF";
}
