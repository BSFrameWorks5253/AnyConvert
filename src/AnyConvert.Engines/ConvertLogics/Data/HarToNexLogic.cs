using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → NEXUS.</summary>
public sealed class HarToNexLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to NEXUS";
}
