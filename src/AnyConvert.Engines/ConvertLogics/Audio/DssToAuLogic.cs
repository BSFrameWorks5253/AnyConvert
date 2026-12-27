using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → AU.</summary>
public sealed class DssToAuLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to AU";
}
