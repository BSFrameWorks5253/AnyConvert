using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for FODP → ODP.</summary>
public sealed class FodpToOdpLogic : ConversionPairLogicBase
{
    public override string From => "fodp";
    public override string To => "odp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "FODP to ODP";
}
