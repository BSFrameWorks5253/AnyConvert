using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → E-AC3.</summary>
public sealed class OpusToEac3Logic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to E-AC3";
}
