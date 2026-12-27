using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → WMA.</summary>
public sealed class FlvToWmaLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to WMA";
}
