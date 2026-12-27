using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → AC3.</summary>
public sealed class MkvToAc3Logic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to AC3";
}
