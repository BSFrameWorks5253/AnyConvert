using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → MPEG.</summary>
public sealed class MkvToMpgLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to MPEG";
}
