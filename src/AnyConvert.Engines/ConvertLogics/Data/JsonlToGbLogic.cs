using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → GenBank.</summary>
public sealed class JsonlToGbLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to GenBank";
}
