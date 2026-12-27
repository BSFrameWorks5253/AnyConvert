using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for ODP → POTM.</summary>
public sealed class OdpToPotmLogic : ConversionPairLogicBase
{
    public override string From => "odp";
    public override string To => "potm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "ODP to POTM";
}
