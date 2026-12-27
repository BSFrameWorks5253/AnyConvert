using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → CAF.</summary>
public sealed class DssToCafLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to CAF";
}
