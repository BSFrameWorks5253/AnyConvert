using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON → NEXUS.</summary>
public sealed class JsonToNexLogic : ConversionPairLogicBase
{
    public override string From => "json";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON to NEXUS";
}
