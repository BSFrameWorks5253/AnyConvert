using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTM → ODP.</summary>
public sealed class PptmToOdpLogic : ConversionPairLogicBase
{
    public override string From => "pptm";
    public override string To => "odp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTM to ODP";
}
