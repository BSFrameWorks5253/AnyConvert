using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → AAC.</summary>
public sealed class MkvToAacLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to AAC";
}
