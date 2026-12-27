using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → M4A.</summary>
public sealed class FlvToM4aLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to M4A";
}
