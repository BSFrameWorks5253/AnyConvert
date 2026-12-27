using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for ODP → PPSM.</summary>
public sealed class OdpToPpsmLogic : ConversionPairLogicBase
{
    public override string From => "odp";
    public override string To => "ppsm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "ODP to PPSM";
}
