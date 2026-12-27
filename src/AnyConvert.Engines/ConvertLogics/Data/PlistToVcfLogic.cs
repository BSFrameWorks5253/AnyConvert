using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → vCard.</summary>
public sealed class PlistToVcfLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to vCard";
}
