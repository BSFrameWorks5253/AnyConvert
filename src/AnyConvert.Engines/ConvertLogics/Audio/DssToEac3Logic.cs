using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → E-AC3.</summary>
public sealed class DssToEac3Logic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to E-AC3";
}
