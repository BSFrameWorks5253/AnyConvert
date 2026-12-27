using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for ODP → POTX.</summary>
public sealed class OdpToPotxLogic : ConversionPairLogicBase
{
    public override string From => "odp";
    public override string To => "potx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "ODP to POTX";
}
