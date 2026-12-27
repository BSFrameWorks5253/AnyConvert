using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → AC3.</summary>
public sealed class FlvToAc3Logic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to AC3";
}
