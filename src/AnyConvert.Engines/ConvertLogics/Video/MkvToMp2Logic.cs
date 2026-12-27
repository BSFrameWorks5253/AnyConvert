using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → MP2.</summary>
public sealed class MkvToMp2Logic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to MP2";
}
