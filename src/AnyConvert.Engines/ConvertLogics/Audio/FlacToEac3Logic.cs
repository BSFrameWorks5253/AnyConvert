using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → E-AC3.</summary>
public sealed class FlacToEac3Logic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to E-AC3";
}
