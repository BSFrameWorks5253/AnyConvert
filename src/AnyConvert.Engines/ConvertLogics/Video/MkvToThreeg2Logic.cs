using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → 3G2.</summary>
public sealed class MkvToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to 3G2";
}
