using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → AC3.</summary>
public sealed class OpusToAc3Logic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to AC3";
}
