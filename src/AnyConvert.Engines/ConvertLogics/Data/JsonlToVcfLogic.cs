using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → vCard.</summary>
public sealed class JsonlToVcfLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to vCard";
}
