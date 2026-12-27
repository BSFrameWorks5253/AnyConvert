using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → MP2.</summary>
public sealed class OpusToMp2Logic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to MP2";
}
