using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for ODP → PPSX.</summary>
public sealed class OdpToPpsxLogic : ConversionPairLogicBase
{
    public override string From => "odp";
    public override string To => "ppsx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "ODP to PPSX";
}
