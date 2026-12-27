using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → GPL (GIMP palette).</summary>
public sealed class NexToGplLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to GPL (GIMP palette)";
}
