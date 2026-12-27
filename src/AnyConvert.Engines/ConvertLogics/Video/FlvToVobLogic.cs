using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → VOB.</summary>
public sealed class FlvToVobLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to VOB";
}
