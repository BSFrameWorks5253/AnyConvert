using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → MKV.</summary>
public sealed class FlvToMkvLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to MKV";
}
