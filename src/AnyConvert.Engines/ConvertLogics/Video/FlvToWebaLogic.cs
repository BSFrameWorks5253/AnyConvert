using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → WEBA.</summary>
public sealed class FlvToWebaLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to WEBA";
}
