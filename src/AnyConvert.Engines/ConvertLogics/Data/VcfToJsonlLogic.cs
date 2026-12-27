using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → JSON Lines.</summary>
public sealed class VcfToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to JSON Lines";
}
