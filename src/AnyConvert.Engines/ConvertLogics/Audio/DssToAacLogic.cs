using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → AAC.</summary>
public sealed class DssToAacLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to AAC";
}
