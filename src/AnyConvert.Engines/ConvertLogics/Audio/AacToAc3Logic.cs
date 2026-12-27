using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → AC3.</summary>
public sealed class AacToAc3Logic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to AC3";
}
