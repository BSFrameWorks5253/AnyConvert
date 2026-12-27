using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → M4A.</summary>
public sealed class DssToM4aLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to M4A";
}
