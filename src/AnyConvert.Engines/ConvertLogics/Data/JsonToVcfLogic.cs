using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON → vCard.</summary>
public sealed class JsonToVcfLogic : ConversionPairLogicBase
{
    public override string From => "json";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON to vCard";
}
