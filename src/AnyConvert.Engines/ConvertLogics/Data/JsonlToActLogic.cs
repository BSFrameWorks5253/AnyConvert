using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → ACT (Adobe Color Table).</summary>
public sealed class JsonlToActLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to ACT (Adobe Color Table)";
}
