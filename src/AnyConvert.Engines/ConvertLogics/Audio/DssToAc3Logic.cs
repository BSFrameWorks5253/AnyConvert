using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → AC3.</summary>
public sealed class DssToAc3Logic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to AC3";
}
