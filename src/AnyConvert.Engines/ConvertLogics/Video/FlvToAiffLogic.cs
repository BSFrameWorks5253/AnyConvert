using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → AIFF.</summary>
public sealed class FlvToAiffLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to AIFF";
}
