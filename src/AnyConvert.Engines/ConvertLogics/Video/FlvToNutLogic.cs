using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → NUT.</summary>
public sealed class FlvToNutLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to NUT";
}
