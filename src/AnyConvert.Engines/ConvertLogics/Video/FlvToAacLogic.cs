using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → AAC.</summary>
public sealed class FlvToAacLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to AAC";
}
