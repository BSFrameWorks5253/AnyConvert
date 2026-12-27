using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → E-AC3.</summary>
public sealed class AacToEac3Logic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to E-AC3";
}
