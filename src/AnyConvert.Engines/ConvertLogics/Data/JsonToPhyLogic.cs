using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON → PHYLIP.</summary>
public sealed class JsonToPhyLogic : ConversionPairLogicBase
{
    public override string From => "json";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON to PHYLIP";
}
