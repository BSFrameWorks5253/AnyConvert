using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → AC3.</summary>
public sealed class DtsToAc3Logic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to AC3";
}
