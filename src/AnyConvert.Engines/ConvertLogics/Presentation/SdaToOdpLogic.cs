using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for SDA → ODP.</summary>
public sealed class SdaToOdpLogic : ConversionPairLogicBase
{
    public override string From => "sda";
    public override string To => "odp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "SDA to ODP";
}
