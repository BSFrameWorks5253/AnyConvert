using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON → ACT (Adobe Color Table).</summary>
public sealed class JsonToActLogic : ConversionPairLogicBase
{
    public override string From => "json";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON to ACT (Adobe Color Table)";
}
