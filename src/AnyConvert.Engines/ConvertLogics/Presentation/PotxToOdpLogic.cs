using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTX → ODP.</summary>
public sealed class PotxToOdpLogic : ConversionPairLogicBase
{
    public override string From => "potx";
    public override string To => "odp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTX to ODP";
}
