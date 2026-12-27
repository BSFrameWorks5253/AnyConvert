using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSX → ODP.</summary>
public sealed class PpsxToOdpLogic : ConversionPairLogicBase
{
    public override string From => "ppsx";
    public override string To => "odp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSX to ODP";
}
