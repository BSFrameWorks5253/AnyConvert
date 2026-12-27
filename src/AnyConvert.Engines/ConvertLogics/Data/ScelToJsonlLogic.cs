using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → JSON Lines.</summary>
public sealed class ScelToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to JSON Lines";
}
