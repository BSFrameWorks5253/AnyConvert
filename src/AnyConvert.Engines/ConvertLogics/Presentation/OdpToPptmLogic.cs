using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for ODP → PPTM.</summary>
public sealed class OdpToPptmLogic : ConversionPairLogicBase
{
    public override string From => "odp";
    public override string To => "pptm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "ODP to PPTM";
}
