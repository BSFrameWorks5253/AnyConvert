using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTM → ODP.</summary>
public sealed class PotmToOdpLogic : ConversionPairLogicBase
{
    public override string From => "potm";
    public override string To => "odp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTM to ODP";
}
