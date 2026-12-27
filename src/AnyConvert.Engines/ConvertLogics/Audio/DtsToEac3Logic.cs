using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → E-AC3.</summary>
public sealed class DtsToEac3Logic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to E-AC3";
}
