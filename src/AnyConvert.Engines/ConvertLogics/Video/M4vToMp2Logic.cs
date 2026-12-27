using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4V → MP2.</summary>
public sealed class M4vToMp2Logic : ConversionPairLogicBase
{
    public override string From => "m4v";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4V to MP2";
}
