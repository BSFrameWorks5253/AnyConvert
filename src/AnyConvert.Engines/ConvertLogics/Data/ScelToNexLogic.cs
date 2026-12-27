using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → NEXUS.</summary>
public sealed class ScelToNexLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to NEXUS";
}
