using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GenBank → JSON Lines.</summary>
public sealed class GbToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "gb";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GenBank to JSON Lines";
}
