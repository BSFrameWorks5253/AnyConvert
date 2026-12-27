using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → AC3.</summary>
public sealed class FlacToAc3Logic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to AC3";
}
