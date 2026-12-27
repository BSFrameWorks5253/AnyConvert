using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → AIFF.</summary>
public sealed class DssToAiffLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to AIFF";
}
