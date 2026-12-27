using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → WMV.</summary>
public sealed class FlvToWmvLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to WMV";
}
