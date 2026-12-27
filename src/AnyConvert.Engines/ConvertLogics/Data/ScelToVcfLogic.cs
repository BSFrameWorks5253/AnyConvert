using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → vCard.</summary>
public sealed class ScelToVcfLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to vCard";
}
