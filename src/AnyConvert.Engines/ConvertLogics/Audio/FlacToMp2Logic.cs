using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → MP2.</summary>
public sealed class FlacToMp2Logic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to MP2";
}
