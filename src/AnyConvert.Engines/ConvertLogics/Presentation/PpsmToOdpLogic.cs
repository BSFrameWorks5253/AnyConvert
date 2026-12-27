using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSM → ODP.</summary>
public sealed class PpsmToOdpLogic : ConversionPairLogicBase
{
    public override string From => "ppsm";
    public override string To => "odp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSM to ODP";
}
