using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → AU.</summary>
public sealed class FlvToAuLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to AU";
}
