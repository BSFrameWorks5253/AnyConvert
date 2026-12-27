using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → NEXUS.</summary>
public sealed class RisToNexLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to NEXUS";
}
